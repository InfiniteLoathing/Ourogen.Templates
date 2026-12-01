using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ValueSyntax : TemplateSyntax, ITemplateValue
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

        public TemplateValueType Type => this.ValueParts.Last().Type;

        public bool IsArray => this.ValueParts.Last().IsArray;
    }
}