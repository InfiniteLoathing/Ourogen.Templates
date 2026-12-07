namespace Ourogen.Templates.Semantics.Symbols
{
    internal class TemplatePropertySymbol : IHasTemplateValueType
    {
        public TemplatePropertySymbol(ITemplateTypeSymbol typeSymbol, string name, bool isArray)
        {
            this.TypeSymbol = typeSymbol;
            this.Name = name;
            this.IsArray = isArray;
        }

        public ITemplateTypeSymbol TypeSymbol { get; }

        public string Name { get; set; }

        public TemplateType Type => this.TypeSymbol.Type;

        public bool IsArray { get; }
    }
}