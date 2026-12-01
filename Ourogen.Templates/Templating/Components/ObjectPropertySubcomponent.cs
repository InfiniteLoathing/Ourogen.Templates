using Ourogen.Templates.Semantics.Symbols;

namespace Ourogen.Templates.Templating.Components
{
    internal class ObjectPropertySubcomponent
    {
        public static ObjectPropertySubcomponent Create(ValuePropertySymbol propertySymbol)
        {
            return new ObjectPropertySubcomponent(propertySymbol.TypeSymbol.ToCSharpTypeName(), propertySymbol.Name);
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