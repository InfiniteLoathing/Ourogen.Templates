using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class IfDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.If;

        public IfDirectiveSyntax(bool inverted, ValueSyntax condition, TextSpan textSpan) : base(textSpan)
        {
            this.Inverted = inverted;
            this.Condition = condition;
        }
        
        public bool Inverted { get; }

        public ValueSyntax Condition { get; }
    }
}