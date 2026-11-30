using Ourogen.Templates.Extensions;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Semantics.Symbols;

namespace Ourogen.Templates.Templating
{
    internal class ObjectPropertyDefinition
    {
        public static ObjectPropertyDefinition Create(ValuePropertySymbol propertySymbol)
        {
            return new ObjectPropertyDefinition(propertySymbol.TypeSymbol.ToCSharpTypeName(), propertySymbol.Name);
        }
        
        public ObjectPropertyDefinition(string typeName, string name)
        {
            this.TypeName = typeName;
            this.Name = name;
        }

        public string TypeName { get; }
        
        public string Name { get; }
    }
}