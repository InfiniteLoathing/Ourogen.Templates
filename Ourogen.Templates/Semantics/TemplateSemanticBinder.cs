using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Semantics.Scopes;
using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class TemplateSemanticBinder
    {
        public static TemplateSemantics Bind(
            TemplateSyntaxTree syntaxTree,
            IDiagnosticHandler diagnosticHandler,
            CancellationToken cancellationToken)
        {
            var walker = new Walker(diagnosticHandler, cancellationToken);
            walker.Walk(syntaxTree);
            return new TemplateSemantics(walker.TemplateValuesType, walker.TemplateValuesSemantic, walker.Semantics);
        }
        
        private class Walker : TemplateSyntaxWalker
        {
            private readonly IDiagnosticHandler _diagnosticHandler;
            private readonly CancellationToken _cancellationToken;
            private readonly Stack<ISemanticScope> _semanticScopes = new Stack<ISemanticScope>();


            public Walker(IDiagnosticHandler diagnosticHandler, CancellationToken cancellationToken)
            {
                _diagnosticHandler = diagnosticHandler;
                _cancellationToken = cancellationToken;

                this.TemplateValuesType = ValueSymbolFactory.CreateExtensible(
                    type: SemanticConstants.TemplateValuesValueType,
                    name: SemanticConstants.TemplateValuesName);

                this.TemplateValuesSemantic = new ValueSemantic(
                    variableName: SemanticConstants.TemplateValuesParameter,
                    typeSymbol: this.TemplateValuesType,
                    isArray: false);
            }

            public Dictionary<ValueSyntax, ValueSemantic> Semantics { get; } = new Dictionary<ValueSyntax, ValueSemantic>();

            public ExtensibleValueTypeSymbol TemplateValuesType { get; }

            public ValueSemantic TemplateValuesSemantic { get; }

            protected override void EnterRootNode(TemplateSyntaxTree templateSyntaxTree)
            {
                _cancellationToken.ThrowIfCancellationRequested();
                _semanticScopes.Push(new TemplateValuesSemanticScope(this.TemplateValuesSemantic));
            }

            protected override void ExitRootNode(TemplateSyntaxTree templateSyntaxTree)
            {
                _cancellationToken.ThrowIfCancellationRequested();
                _semanticScopes.Pop();
            }

            protected override void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective)
            {
                _cancellationToken.ThrowIfCancellationRequested();
                if (!this.TryBindValue(forEachDirective.Array, out var arraySemantic))
                {
                    _semanticScopes.Push(InvalidScope.Instance);
                    return;
                }

                if (!arraySemantic.IsArray)
                {
                    // current: report invalid directive argument
                    _semanticScopes.Push(InvalidScope.Instance);
                    return;
                }

                if (forEachDirective.Iterator.ValueParts.Length != 1)
                {
                    // current: report invalid iterator (or maybe something more generic?)
                    return;
                }

                var iteratorPartSyntax = forEachDirective.Iterator.ValueParts.Single();

                if (iteratorPartSyntax.IsArray || arraySemantic.Type != iteratorPartSyntax.Type)
                {
                    // current: report invalid directive argument
                    return;
                }

                var iteratorSemantic = new ValueSemantic(
                    $"{SemanticConstants.ForeachPrefix}{iteratorPartSyntax.Identifier}",
                    arraySemantic.TypeSymbol,
                    false);

                this.Semantics.Add(forEachDirective.Iterator, iteratorSemantic);

                _semanticScopes.Push(new ForEachSemanticScope(iteratorSemantic, iteratorPartSyntax.Identifier));
            }

            protected override void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                _semanticScopes.Pop();
            }

            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                foreach (var replaceDirectiveValue in replaceDirective.Values)
                {
                    if (!this.TryBindValue(replaceDirectiveValue, out var semantic))
                    {
                        return;
                    }

                    if (semantic.Type != TemplateValueType.String || semantic.IsArray)
                    {
                        // current: report invalid directive argument
                    }
                }
            }

            protected override void EnterIfDirective(IfDirectiveSyntax ifDirective)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                if (!this.TryBindValue(ifDirective.Condition, out var semantic))
                {
                    return;
                }

                if (semantic.Type != TemplateValueType.Bool || semantic.IsArray)
                {
                    // current: report invalid directive argument
                }
            }

            private bool TryBindValue(ValueSyntax value, out ValueSemantic semantic)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                if (!this.TryResolveScope(value.ValueParts.First(), out semantic))
                {
                    semantic = null;
                    return false;
                }

                foreach (var valuePart in value.ValueParts.Skip(1))
                {
                    if (semantic.TryGetProperty(valuePart.Identifier, out var resolvedSemantic))
                    {
                        if (!resolvedSemantic.ValueMatches(valuePart))
                        {
                            // current: report mismatch diagnostic
                            semantic = null;
                            return false;
                        }

                        semantic = resolvedSemantic;
                        continue;
                    }

                    if (!semantic.TryRegisterProperty(valuePart, out var registeredSemantic))
                    {
                        // current: report registration failure
                        semantic = null;
                        return false;
                    }

                    semantic = registeredSemantic;
                }

                this.Semantics.Add(value, semantic);
                return true;
            }

            private bool TryResolveScope(ValuePartSyntax valuePart, out ValueSemantic scopedSemantic)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                foreach (var scope in _semanticScopes)
                {
                    if (scope.TryGet(valuePart.Identifier, out var matchedSemantic))
                    {
                        if (!matchedSemantic.ValueMatches(valuePart))
                        {
                            //current: report mismatch here
                            scopedSemantic = null;
                            return false;
                        }

                        scopedSemantic = matchedSemantic;
                        return true;
                    }

                    if (scope.TryRegister(valuePart, out matchedSemantic))
                    {
                        scopedSemantic = matchedSemantic;
                        return true;
                    }
                }

                // current: create fatal error diagnostics for exceptional exceptions like this (rename exception type?)
                throw new InvalidTemplateException($"Unable to resolve semantic scope for {valuePart.Identifier}");
            }
        }
    }
}