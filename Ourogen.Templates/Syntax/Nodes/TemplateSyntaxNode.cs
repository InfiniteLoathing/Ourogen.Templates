using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal abstract class TemplateSyntaxNode : TemplateSyntax
    {
        public abstract TemplateSyntaxNodeKind SyntaxNodeKind { get; }

        protected TemplateSyntaxNode(TextSpan textSpan) : base(textSpan)
        {
        }

        public TemplateSyntaxNode PreviousSibling { get; set; }

        public TemplateSyntaxNode NextSibling { get; set; }

        public TemplateSyntaxContainerNode Parent { get; set; }
    }
}