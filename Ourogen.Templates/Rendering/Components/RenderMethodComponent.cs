using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp;
using Ourogen.Templates.Replacements;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Rendering.Components
{
    internal class RenderMethodComponent : ITemplateComponent
    {
        private readonly TemplateSyntaxTree _syntaxTree;
        private readonly TemplateSemantics _semantics;

        public RenderMethodComponent(TemplateSyntaxTree syntaxTree, TemplateSemantics semantics)
        {
            _syntaxTree = syntaxTree;
            _semantics = semantics;
        }

        public void Render(IndentedTextWriter writer)
        {
            var valuesType = _semantics.TemplateValuesSymbol.ToCSharpTypeName();
            var valuesAccess = _semantics.TemplateValuesSemantic.Access;
            writer.WriteLine(_semantics.TemplateValuesSymbol.Properties.Count == 0
                ? "public static string Render()"
                : $"public static string Render({valuesType} {valuesAccess})");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine($"var {RenderingConstants.StringBuilder} = new System.Text.StringBuilder();");
            var context = new RenderMethodState(writer, _semantics);
            WalkerInstance.Walk(_syntaxTree, context);
            writer.WriteLine($"return {RenderingConstants.StringBuilder}.ToString();");
            writer.Indent--;
            writer.WriteLine("}");
        }

        private class RenderMethodState
        {
            public RenderMethodState(IndentedTextWriter writer, TemplateSemantics semantics)
            {
                this.Writer = writer;
                this.Semantics = semantics;
            }

            public IndentedTextWriter Writer { get; }

            public TemplateSemantics Semantics { get; }

            public ReplacementMatcher ReplacementMatcher { get; } = new ReplacementMatcher();

            public void RenderText(string text) =>
                this.Writer.WriteLine(
                    $"{RenderingConstants.StringBuilder}.Append({SymbolDisplay.FormatLiteral(text, true)});");

            public void RenderReplacement(string propertyName) =>
                this.Writer.WriteLine(
                    $"{RenderingConstants.StringBuilder}.Append({propertyName});");
        }

        private static readonly Walker WalkerInstance = new Walker();

        // Shares logic with ReplacementHighlighter.Walker, remember to update both when changing
        private class Walker : TemplateSyntaxWalker<RenderMethodState>
        {

            protected override void EnterRemoveDirective(RemoveDirectiveSyntax removeDirective, Context context)
            {
                context.SkipChildren(removeDirective);
            }

            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context)
            {
                var delimiterValues = replaceDirective.Arguments
                    .Select(x => new Replacement(x, context.State.Semantics.ValueSemantics[x.Replacement.Value].Access))
                    .ToImmutableArray();

                context.State.ReplacementMatcher.PushDelimiters(delimiterValues);
            }

            protected override void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context)
            {
                context.State.ReplacementMatcher.PopDelimiters();
            }

            protected override void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                var iteratorSemantic = context.State.Semantics.ValueSemantics[forEachDirective.Iterator].Access;
                var arraySemantic = context.State.Semantics.ValueSemantics[forEachDirective.Array.Value].Access;

                if (forEachDirective.Iterator.Type == TemplateType.String)
                {
                    var replaceValue = new Replacement(forEachDirective, iteratorSemantic);
                    context.State.ReplacementMatcher.PushDelimiters(ImmutableArray.Create(replaceValue));
                }

                context.State.Writer.WriteLine($"foreach(var {iteratorSemantic} in {arraySemantic})");
                context.State.Writer.WriteLine("{");
                context.State.Writer.Indent++;
            }

            protected override void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context)
            {
                if (forEachDirective.Iterator.Type == TemplateType.String)
                {
                    context.State.ReplacementMatcher.PopDelimiters();
                }

                context.State.Writer.Indent--;
                context.State.Writer.WriteLine("}");
            }

            protected override void EnterIfDirective(IfDirectiveSyntax ifDirective, Context context)
            {
                var conditionProperty =  context.State.Semantics.ValueSemantics[ifDirective.Condition.Value].Access;
                context.State.Writer.WriteLine(ifDirective.Inverted ? $"if (!{conditionProperty})" : $"if ({conditionProperty})");
                context.State.Writer.WriteLine("{");
                context.State.Writer.Indent++;
            }

            protected override void ExitIfDirective(IfDirectiveSyntax ifDirective, Context context)
            {
                context.State.Writer.Indent--;
                context.State.Writer.WriteLine("}");
            }

            protected override void VisitTextDirective(TextSyntax text, Context context)
            {
                var index = 0;

                foreach (var match in context.State.ReplacementMatcher.Match(text.Text))
                {
                    context.State.RenderText(text.Text.Substring(index, match.TextSpan.Start - index));
                    context.State.RenderReplacement(match.Access);
                    index = match.TextSpan.End;
                }

                context.State.RenderText(text.Text.Substring(index, text.Text.Length - index));
            }
        }
    }
}