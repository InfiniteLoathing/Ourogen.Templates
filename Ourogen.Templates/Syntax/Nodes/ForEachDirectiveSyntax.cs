using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ForEachDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.ForEach;

        public ForEachDirectiveSyntax(
            ValueSyntax iterator,
            ReplacementTextSyntax iteratorReplacementText,
            ValueAccessSyntax array,
            TextSpan textSpan) : base(textSpan)
        {
            this.Iterator = iterator;
            this.Array = array;
            this.IteratorReplacementText = iteratorReplacementText;
        }

        public ValueSyntax Iterator { get; }
        
        public ReplacementTextSyntax IteratorReplacementText { get; }

        public ValueAccessSyntax Array { get; }
    }
}