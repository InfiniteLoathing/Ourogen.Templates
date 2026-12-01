using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class InvalidDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.Invalid;
        
        public InvalidDirectiveSyntax(TextSpan textSpan) : base(textSpan)
        {
        }

    }
}