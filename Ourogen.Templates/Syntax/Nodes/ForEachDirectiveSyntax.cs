using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ForEachDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.ForEach;

        public ForEachDirectiveSyntax(ValueSyntax iterator, ValueSyntax array, TextSpan textSpan) : base(textSpan)
        {
            this.Iterator = iterator;
            this.Array = array;
        }

        public ValueSyntax Iterator { get; }

        public ValueSyntax Array { get; }
    }
}