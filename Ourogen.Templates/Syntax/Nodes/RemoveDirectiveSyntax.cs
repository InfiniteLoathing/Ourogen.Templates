using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class RemoveDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.Remove;
        
        public RemoveDirectiveSyntax(TextSpan textSpan) : base(textSpan)
        {
        }
    }
}