using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ValueAccessSyntax : TemplateSyntax
    {
        public ValueAccessSyntax(
            ImmutableArray<ValueSyntax> values,
            TextSpan textSpan) : base(textSpan)
        {
            this.Values = values;
        }
        
        public ImmutableArray<ValueSyntax> Values { get; }

        public ValueSyntax Value => this.Values.Last();
    }
}