using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ReplacementTextSyntax : TemplateSyntax
    {
        public ReplacementTextSyntax(string text, TextSpan textSpan) : base(textSpan)
        {
            this.Text = text;
        }

        public string Text { get; }
    }
}