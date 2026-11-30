using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ValueSyntax : TemplateSyntax
    {
        public ValueSyntax(
            ImmutableArray<ValuePartSyntax> valueParts,
            QuotedStringSyntax replacementText,
            TextSpan textSpan) : base(textSpan)
        {
            this.ValueParts = valueParts;
            this.ReplacementText = replacementText;
        }
        
        public ImmutableArray<ValuePartSyntax> ValueParts { get; }
        
        public QuotedStringSyntax ReplacementText { get; }
    }
}