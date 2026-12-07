using System.Collections.Generic;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Symbols
{
    internal class ExtensibleObjectTemplateTypeSymbol : ITemplateTypeSymbol
    {
        public ExtensibleObjectTemplateTypeSymbol(string name)
        {
            this.Name = name;
            this.Properties = new Dictionary<string, TemplatePropertySymbol>();
        }

        public TemplateType Type => TemplateType.Object;

        public string Name { get; }

        public Dictionary<string, TemplatePropertySymbol> Properties { get; }

        public bool TryGetProperty(string identifier, out TemplatePropertySymbol propertySymbol)
        {
            return this.Properties.TryGetValue(identifier, out propertySymbol);
        }

        public bool CanRegisterProperties => true;

        public void RegisterProperty(ValueSyntax syntax, out TemplatePropertySymbol propertySymbol)
        {
            propertySymbol = ValueSymbolFactory.CreateProperty(syntax);
            this.Properties.Add(syntax.Identifier, propertySymbol);
        }

        public string ToCSharpTypeName()
        {
            return $"{this.Name}Base";
        }
    }
}