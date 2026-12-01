using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class TextSyntax : TemplateSyntaxNode
    {
        public override TemplateSyntaxNodeKind SyntaxNodeKind => TemplateSyntaxNodeKind.Text;

        public TextSyntax(string text, TextSpan textSpan) : base(textSpan)
        {
            this.Text = text;
        }

        public string Text { get; }
    }
}