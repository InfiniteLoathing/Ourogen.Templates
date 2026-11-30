using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal abstract class TemplateSyntaxContainerNode : TemplateSyntaxNode
    {
        protected TemplateSyntaxContainerNode(TextSpan textSpan) : base(textSpan)
        {
        }

        public TemplateSyntaxNode FirstChild { get; private set; }
        
        public TemplateSyntaxNode LastChild { get; private set; }

        public void AddChild(TemplateSyntaxNode child)
        {
            child.Parent = this;
            
            if (this.FirstChild == null)
            {
                this.FirstChild = child;
                this.LastChild = child;
                return;
            }

            var previous = this.LastChild;
            previous.NextSibling = child;
            child.PreviousSibling = previous;
            this.LastChild = child;
        }
    }
}