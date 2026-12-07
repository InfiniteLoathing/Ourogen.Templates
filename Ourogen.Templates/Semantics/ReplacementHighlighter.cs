using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Replacements;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal static class ReplacementHighlighter
    {
        public static void HighlightReplacements(
            TemplateSyntaxTree syntaxTree,
            TemplateSemantics semantics,
            IDiagnosticHandler diagnosticHandler)
        {
            var state = new ReplacementHighlighterState(semantics, diagnosticHandler);
            WalkerInstance.Walk(syntaxTree, state);
        }

        private class ReplacementHighlighterState
        {
            private readonly IDiagnosticHandler _diagnosticHandler;

            public ReplacementHighlighterState(TemplateSemantics semantics, IDiagnosticHandler diagnosticHandler)
            {
                this.Semantics = semantics;
                _diagnosticHandler = diagnosticHandler;
            }

            public TemplateSemantics Semantics { get; }
            
            public ReplacementMatcher ReplacementMatcher { get; } = new ReplacementMatcher();

            public void HighlightReplacement(string valueName, TextSpan textSpan) =>
                _diagnosticHandler.Handle(new ValueReplacementDiagnostic(valueName), textSpan);
        }

        private static readonly Walker WalkerInstance = new Walker();
        
        // Shares logic with RenderMethodComponent.Walker, remember to update both when changing
        private class Walker : TemplateSyntaxWalker<ReplacementHighlighterState>
        {
            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context)
            {
                var delimiterValues = ImmutableArray.CreateBuilder<Replacement>();
                foreach (var argument in replaceDirective.Arguments)
                {
                    if (argument.Replacement.Value.Type != TemplateType.String
                        || argument.Replacement.Value.IsArray)
                    {
                        continue;
                    }
                    
                    delimiterValues.Add(
                        new Replacement(
                            argument,
                            context.State.Semantics.ValueSemantics[argument.Replacement.Value].Access));
                }
                
                context.State.ReplacementMatcher.PushDelimiters(delimiterValues.DrainToImmutable());
            }

            protected override void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context)
            {
                context.State.ReplacementMatcher.PopDelimiters();
            }

            protected override void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                var iteratorSemantic = context.State.Semantics.ValueSemantics[forEachDirective.Iterator].Access;

                if (forEachDirective.Iterator.Type == TemplateType.String)
                {
                    var replaceValue = new Replacement(forEachDirective, iteratorSemantic);
                    context.State.ReplacementMatcher.PushDelimiters(ImmutableArray.Create(replaceValue));
                }
            }

            protected override void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                if (forEachDirective.Iterator.Type == TemplateType.String)
                {
                    context.State.ReplacementMatcher.PopDelimiters();
                }
            }

            protected override void VisitTextDirective(TextSyntax text, Context context)
            {
                foreach (var match in context.State.ReplacementMatcher.Match(text.Text, text.TextSpan.Start))
                {
                    context.State.HighlightReplacement(
                        match.Access,
                        match.TextSpan);
                }
            }
        }
    }
}