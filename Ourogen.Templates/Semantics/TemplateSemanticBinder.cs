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
    internal static class TemplateSemanticBinder
    {
        public static TemplateSemantics Bind(
            TemplateSyntaxTree syntaxTree,
            IDiagnosticHandler diagnosticHandler,
            CancellationToken cancellationToken)
        {
            var state = new SemanticBindingState(diagnosticHandler, cancellationToken);
            WalkerInstance.Walk(syntaxTree, state);
            return new TemplateSemantics(state.TemplateValuesSymbol, state.TemplateValuesSemantic, state.Semantics);
        }

        private class SemanticBindingState
        {

            public SemanticBindingState(IDiagnosticHandler diagnosticHandler, CancellationToken cancellationToken)
            {
                this.DiagnosticHandler = diagnosticHandler;
                this.CancellationToken = cancellationToken;
                this.SemanticScopes = new Stack<ISemanticScope>();
                this.InvalidScopes = new HashSet<DirectiveSyntax>();

                this.TemplateValuesSymbol = ValueSymbolFactory.CreateExtensibleObject(
                    type: SemanticConstants.TemplateValuesValueType,
                    name: SemanticConstants.TemplateValuesName);

                this.TemplateValuesSemantic = new ValueSemantic(
                    access: SemanticConstants.TemplateValuesParameter,
                    typeSymbol: this.TemplateValuesSymbol,
                    isArray: false);

                this.Semantics = new Dictionary<ValueSyntax, ValueSemantic>();
            }

            public IDiagnosticHandler DiagnosticHandler { get; }

            public CancellationToken CancellationToken { get; }

            public Stack<ISemanticScope> SemanticScopes { get; }

            public HashSet<DirectiveSyntax> InvalidScopes { get; }

            public ExtensibleObjectTemplateTypeSymbol TemplateValuesSymbol { get; }

            public ValueSemantic TemplateValuesSemantic { get; }

            public Dictionary<ValueSyntax, ValueSemantic> Semantics { get; }

            public bool TryBindValue(ValueAccessSyntax valueAccess, out ValueSemantic semantic)
            {
                this.CancellationToken.ThrowIfCancellationRequested();

                if (!this.TryResolveScope(valueAccess.Values.First(), out semantic))
                {
                    semantic = null;
                    return false;
                }

                foreach (var valuePart in valueAccess.Values.Skip(1))
                {
                    if (semantic.TryGetProperty(valuePart.Identifier, out var resolvedSemantic))
                    {
                        if (!resolvedSemantic.ValueMatches(valuePart))
                        {
                            this.DiagnosticHandler.Handle(
                                new ValueTypeCollisionDiagnostic(valuePart, resolvedSemantic), valuePart.TextSpan);
                            semantic = null;
                            return false;
                        }

                        semantic = resolvedSemantic;
                        continue;
                    }

                    if (!semantic.CanRegisterProperties)
                    {
                        this.DiagnosticHandler.Handle(
                            new InvalidPropertyAccessDiagnostic(valuePart, semantic), valuePart.TextSpan);
                        semantic = null;
                        return false;
                    }

                    semantic.RegisterProperty(valuePart, out var registeredSemantic);
                    semantic = registeredSemantic;
                }

                this.Semantics.Add(valueAccess.Value, semantic);
                return true;
            }

            private bool TryResolveScope(ValueSyntax value, out ValueSemantic scopedSemantic)
            {
                this.CancellationToken.ThrowIfCancellationRequested();

                foreach (var scope in this.SemanticScopes)
                {
                    if (scope.TryGet(value.Identifier, out var matchedSemantic))
                    {
                        if (!matchedSemantic.ValueMatches(value))
                        {
                            this.DiagnosticHandler.Handle(
                                new ValueTypeCollisionDiagnostic(value, matchedSemantic), value.TextSpan);
                            scopedSemantic = null;
                            return false;
                        }

                        scopedSemantic = matchedSemantic;
                        return true;
                    }

                    if (scope.CanRegisterProperties)
                    {
                        scope.Register(value, out matchedSemantic);
                        scopedSemantic = matchedSemantic;
                        return true;
                    }
                }

                // current: create fatal error diagnostics for exceptional exceptions like this (rename exception type?)
                throw new InvalidTemplateException($"Unable to resolve semantic scope for {value.Identifier}");
            }
        }

        private static readonly Walker WalkerInstance = new Walker();

        private class Walker : TemplateSyntaxWalker<SemanticBindingState>
        {

            protected override void EnterRootNode(TemplateSyntaxTree templateSyntaxTree, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();
                context.State.SemanticScopes.Push(
                    new TemplateValuesScope(context.State.TemplateValuesSemantic));
            }

            protected override void ExitRootNode(TemplateSyntaxTree templateSyntaxTree, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();
                context.State.SemanticScopes.Pop();
            }

            protected override void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();

                if (!forEachDirective.Array.Value.IsArray)
                {
                    context.State.DiagnosticHandler.Handle(
                        new InvalidArgumentDiagnostic(forEachDirective.Array.Value, "Any[]"),
                        forEachDirective.Array.TextSpan);
                    context.State.InvalidScopes.Add(forEachDirective);
                    return;
                }

                if (!context.State.TryBindValue(forEachDirective.Array, out var arraySemantic))
                {
                    context.State.InvalidScopes.Add(forEachDirective);
                    return;
                }


                if (forEachDirective.Iterator.IsArray || arraySemantic.Type != forEachDirective.Iterator.Type)
                {
                    context.State.DiagnosticHandler.Handle(
                        new InvalidArgumentDiagnostic(
                            forEachDirective.Array.Value,
                            arraySemantic.Type.ToDiagnosticTypeName()),
                        forEachDirective.Array.TextSpan);
                    return;
                }

                var iteratorSemantic = new ValueSemantic(
                    $"{SemanticConstants.ForeachPrefix}{forEachDirective.Iterator.Identifier}",
                    arraySemantic.TypeSymbol,
                    false);

                context.State.Semantics.Add(forEachDirective.Iterator, iteratorSemantic);

                context.State.SemanticScopes.Push(
                    new ForEachScope(iteratorSemantic, forEachDirective.Iterator.Identifier));
            }

            protected override void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();

                if (!context.State.InvalidScopes.Contains(forEachDirective))
                {
                    context.State.SemanticScopes.Pop();
                }
            }

            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();

                foreach (var replacement in replaceDirective.Arguments)
                {
                    if (replacement.Replacement.Value.Type != TemplateType.String
                        || replacement.Replacement.Value.IsArray)
                    {
                        context.State.DiagnosticHandler.Handle(
                            new InvalidArgumentDiagnostic(
                                replacement.Replacement.Value,
                                TemplateType.String.ToDiagnosticTypeName()),
                            replacement.Replacement.TextSpan);
                        continue;
                    }

                    if (!context.State.TryBindValue(replacement.Replacement, out _))
                    {
                        return;
                    }
                }
            }

            protected override void EnterIfDirective(IfDirectiveSyntax ifDirective, Context context)
            {
                context.State.CancellationToken.ThrowIfCancellationRequested();

                if (ifDirective.Condition.Value.Type != TemplateType.Bool
                    || ifDirective.Condition.Value.IsArray)
                {
                    context.State.DiagnosticHandler.Handle(
                        new InvalidArgumentDiagnostic(
                            ifDirective.Condition.Value,
                            TemplateType.Bool.ToDiagnosticTypeName()),
                        ifDirective.Condition.TextSpan);
                }

                context.State.TryBindValue(ifDirective.Condition, out _);
            }
        }
    }
}