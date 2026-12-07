using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class TemplateSyntaxTree : TemplateSyntaxContainerNode
    {
        public override TemplateSyntaxNodeKind SyntaxNodeKind => TemplateSyntaxNodeKind.Tree;
        
        public TemplateSyntaxTree(TextSpan textSpan) : base(textSpan)
        {
        }
    }
}