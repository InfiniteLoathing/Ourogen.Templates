using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal abstract class DirectiveSyntax : TemplateSyntaxContainerNode
    {
        public override TemplateSyntaxNodeKind SyntaxNodeKind => TemplateSyntaxNodeKind.Directive;
        
        public abstract DirectiveKind DirectiveKind { get; }
        
        protected DirectiveSyntax(TextSpan textSpan) : base(textSpan)
        {
        }
    }
}