using Ourogen.Templates.Semantics.Symbols;

namespace Ourogen.Templates.Rendering.Components
{
    internal class ObjectPropertySubcomponent
    {
        public static ObjectPropertySubcomponent Create(TemplatePropertySymbol propertySymbol)
        {
            return new ObjectPropertySubcomponent(
                propertySymbol.IsArray
                    ? $"{propertySymbol.TypeSymbol.ToCSharpTypeName()}[]"
                    : propertySymbol.TypeSymbol.ToCSharpTypeName(),
                propertySymbol.Name);
        }
        
        public ObjectPropertySubcomponent(string typeName, string name)
        {
            this.TypeName = typeName;
            this.Name = name;
        }

        public string TypeName { get; }
        
        public string Name { get; }
    }
}