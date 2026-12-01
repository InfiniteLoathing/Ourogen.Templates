namespace Ourogen.Templates.Semantics.Symbols
{
    // current: finalize names
    internal class ValuePropertySymbol : ITemplateValue
    {
        public ValuePropertySymbol(ValueTypeSymbol typeSymbol, string name, bool isArray)
        {
            this.TypeSymbol = typeSymbol;
            this.Name = name;
            this.IsArray = isArray;
        }

        public ValueTypeSymbol TypeSymbol { get; }

        public string Name { get; set; }

        public TemplateValueType Type => this.TypeSymbol.Type;

        public bool IsArray { get; }
    }
}