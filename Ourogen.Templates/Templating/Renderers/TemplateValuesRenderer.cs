using System.CodeDom.Compiler;
using System.IO;

namespace Ourogen.Templates.Templating.Renderers
{
    internal static class TemplateValuesRenderer
    {
        public static string Render(string @namespace, string className, ObjectDefinition objectDefinition)
        {
            using (var writer = new StringWriter())
            using (var indentedWriter = new IndentedTextWriter(writer))
            {
                indentedWriter.WriteLine($"namespace {@namespace}");
                indentedWriter.WriteLine("{");
                indentedWriter.Indent++;
                indentedWriter.WriteLine($"internal class {className}Renderer");
                indentedWriter.WriteLine("{");
                indentedWriter.Indent++;
                
                objectDefinition.Render(indentedWriter);
                
                indentedWriter.Indent--;
                indentedWriter.WriteLine("}");
                indentedWriter.Indent--;
                indentedWriter.WriteLine("}");
                
                return writer.ToString();
            }
        }
    }
}