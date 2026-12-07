using System.Collections.Generic;
using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class TemplateSemantics
    {
        public TemplateSemantics(
            ExtensibleObjectTemplateTypeSymbol templateValuesSymbol,
            ValueSemantic templateValuesSemantic,
            Dictionary<ValueSyntax, ValueSemantic> valueSemantics)
        {
            this.TemplateValuesSymbol = templateValuesSymbol;
            this.TemplateValuesSemantic = templateValuesSemantic;
            this.ValueSemantics = valueSemantics;
        }

        public ExtensibleObjectTemplateTypeSymbol TemplateValuesSymbol { get; }

        public ValueSemantic TemplateValuesSemantic { get; }

        public Dictionary<ValueSyntax, ValueSemantic> ValueSemantics { get; }
    }
}