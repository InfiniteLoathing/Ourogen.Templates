using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.Linq;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Semantics.Symbols;

namespace Ourogen.Templates.Templating
{
    internal class ObjectDefinition
    {
        public static ObjectDefinition CreateFromValue(ExtensibleValueTypeSymbol valueType)
        {
            return new ObjectDefinition(
                typeName: valueType.ToCSharpTypeName(),
                properties: valueType.Properties.Values.Select(ObjectPropertyDefinition.Create).ToImmutableArray(),
                childObjects: valueType.Properties
                    .Select(x => x.Value.TypeSymbol)
                    .OfType<ExtensibleValueTypeSymbol>()
                    .Select(CreateFromValue)
                    .ToImmutableArray()
            );
        }
        
        public ObjectDefinition(
            string typeName,
            ImmutableArray<ObjectPropertyDefinition> properties,
            ImmutableArray<ObjectDefinition> childObjects)
        {
            this.TypeName = typeName;
            this.Properties = properties;
            this.ChildObjects = childObjects;
        }
        
        public string TypeName { get; }

        public ImmutableArray<ObjectPropertyDefinition> Properties { get; }
        
        public ImmutableArray<ObjectDefinition> ChildObjects { get; }

        public void Render(IndentedTextWriter indentedTextWriter)
        {
            indentedTextWriter.WriteLine($"abstract class {this.TypeName}");
            indentedTextWriter.WriteLine("{");
            indentedTextWriter.Indent++;

            foreach (var property in this.Properties)
            {
                indentedTextWriter.WriteLine($"{property.TypeName} {property.Name} {{ get; }}");
            }

            foreach (var childObject in this.ChildObjects)
            {
                childObject.Render(indentedTextWriter);
            }

            indentedTextWriter.Indent--;
            indentedTextWriter.WriteLine("}");
        }
    }
}