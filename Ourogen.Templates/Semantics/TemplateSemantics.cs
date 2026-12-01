using System.Collections.Generic;
using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class TemplateSemantics
    {
        public TemplateSemantics(
            ExtensibleValueTypeSymbol templateValuesSymbol,
            ValueSemantic templateValuesSemantic,
            Dictionary<ValueSyntax, ValueSemantic> valueSemantics)
        {
            this.TemplateValuesSymbol = templateValuesSymbol;
            this.TemplateValuesSemantic = templateValuesSemantic;
            this.ValueSemantics = valueSemantics;
        }

        public ExtensibleValueTypeSymbol TemplateValuesSymbol { get; }

        public ValueSemantic TemplateValuesSemantic { get; }
        
        private Dictionary<ValueSyntax, ValueSemantic> ValueSemantics { get; }
    }
}