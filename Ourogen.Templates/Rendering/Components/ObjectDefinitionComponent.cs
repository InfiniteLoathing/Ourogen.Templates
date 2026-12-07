using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.Linq;
using Ourogen.Templates.Semantics.Symbols;

namespace Ourogen.Templates.Rendering.Components
{
    internal class ObjectDefinitionComponent : ITemplateComponent
    {
        public static ObjectDefinitionComponent CreateFromValue(ExtensibleObjectTemplateTypeSymbol objectSymbol)
        {
            return new ObjectDefinitionComponent(
                typeName: objectSymbol.ToCSharpTypeName(),
                properties: objectSymbol.Properties.Values.Select(ObjectPropertySubcomponent.Create).ToImmutableArray(),
                childObjects: objectSymbol.Properties
                    .Select(x => x.Value.TypeSymbol)
                    .OfType<ExtensibleObjectTemplateTypeSymbol>()
                    .Select(CreateFromValue)
                    .ToImmutableArray()
            );
        }
        
        public ObjectDefinitionComponent(
            string typeName,
            ImmutableArray<ObjectPropertySubcomponent> properties,
            ImmutableArray<ObjectDefinitionComponent> childObjects)
        {
            this.TypeName = typeName;
            this.Properties = properties;
            this.ChildObjects = childObjects;
        }
        
        public string TypeName { get; }

        public ImmutableArray<ObjectPropertySubcomponent> Properties { get; }
        
        public ImmutableArray<ObjectDefinitionComponent> ChildObjects { get; }

        public void Render(IndentedTextWriter indentedTextWriter)
        {
            indentedTextWriter.WriteLine($"public abstract class {this.TypeName}");
            indentedTextWriter.WriteLine("{");
            indentedTextWriter.Indent++;

            foreach (var property in this.Properties)
            {
                indentedTextWriter.WriteLine(
                    $"public abstract {property.TypeName} {property.Name} {{ get; }}");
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