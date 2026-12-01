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
            new Walker(writer, _semantics).Walk(_syntaxTree);
            writer.WriteLine($"return {RenderingConstants.StringBuilder}.ToString();");
            writer.Indent--;
            writer.WriteLine("}");
        }

        private class Walker : TemplateSyntaxWalker
        {
            private readonly IndentedTextWriter _writer;
            private readonly TemplateSemantics _semantics;

            private int _removeNesting = 0;
            private readonly ReplacementMatcher _replacementMatcher = new ReplacementMatcher();

            public Walker(IndentedTextWriter writer, TemplateSemantics semantics)
            {
                _writer = writer;
                _semantics = semantics;
            }

            protected override void EnterRemoveDirective(RemoveDirectiveSyntax removeDirective)
            {
                _removeNesting++;
            }

            protected override void ExitRemoveDirective(RemoveDirectiveSyntax removeDirective)
            {
                _removeNesting--;
            }

            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                var delimiterValues = replaceDirective.Values.Select(x =>
                    new Replacement(ReplacementHelper.GetReplacementText(x),
                        _semantics.ValueSemantics[x].Access)).ToImmutableArray();

                _replacementMatcher.PushDelimiters(delimiterValues);
            }

            protected override void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                _replacementMatcher.PopDelimiters();
            }

            protected override void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                var iteratorProperty = _semantics.ValueSemantics[forEachDirective.Iterator].Access;
                var arrayProperty = _semantics.ValueSemantics[forEachDirective.Array].Access;

                if (forEachDirective.Iterator.Type == TemplateValueType.String)
                {
                    var replaceValue =
                        new Replacement(ReplacementHelper.GetReplacementText(forEachDirective.Iterator),
                            iteratorProperty);
                    _replacementMatcher.PushDelimiters(ImmutableArray.Create(replaceValue));
                }

                _writer.WriteLine($"foreach(var {iteratorProperty} in {arrayProperty})");
                _writer.WriteLine("{");
                _writer.Indent++;
            }

            protected override void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                _writer.Indent--;
                _writer.WriteLine("}");
            }

            protected override void EnterIfDirective(IfDirectiveSyntax ifDirective)
            {
                var conditionProperty = _semantics.ValueSemantics[ifDirective.Condition].Access;
                _writer.WriteLine(ifDirective.Inverted ? $"if (!{conditionProperty})" : $"if ({conditionProperty})");
                _writer.WriteLine("{");
                _writer.Indent++;
            }

            protected override void ExitIfDirective(IfDirectiveSyntax ifDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                _writer.Indent--;
                _writer.WriteLine("}");
            }

            protected override void VisitTextDirective(TextSyntax text)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }

                var index = 0;

                foreach (var match in _replacementMatcher.Match(text.Text))
                {
                    this.RenderText(text.Text.Substring(index, match.TextSpan.Start - index));
                    this.RenderReplacement(match.Access);
                    index = match.TextSpan.End;
                }

                this.RenderText(text.Text.Substring(index, text.Text.Length - index));
            }

            private void RenderText(string text) =>
                _writer.WriteLine(
                    $"{RenderingConstants.StringBuilder}.Append({SymbolDisplay.FormatLiteral(text, true)});");

            private void RenderReplacement(string propertyName) =>
                _writer.WriteLine(
                    $"{RenderingConstants.StringBuilder}.Append({propertyName});");

            private bool ShouldRenderNode()
            {
                return _removeNesting == 0;
            }
        }
    }
}