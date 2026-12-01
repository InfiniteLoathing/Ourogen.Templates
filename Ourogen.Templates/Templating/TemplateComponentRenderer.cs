using System.CodeDom.Compiler;
using System.IO;
using Ourogen.Templates.Templating.Components;

namespace Ourogen.Templates.Templating
{
    internal static class TemplateComponentRenderer
    {
        public static string Render(string rendererNamespace, string rendererClassName, ITemplateComponent component)
        {
            using (var writer = new StringWriter())
            using (var indentedWriter = new IndentedTextWriter(writer))
            {
                indentedWriter.WriteLine($"namespace {rendererNamespace}");
                indentedWriter.WriteLine("{");
                indentedWriter.Indent++;
                indentedWriter.WriteLine($"internal partial class {rendererClassName}");
                indentedWriter.WriteLine("{");
                indentedWriter.Indent++;
                
                component.Render(indentedWriter);
                
                indentedWriter.Indent--;
                indentedWriter.WriteLine("}");
                indentedWriter.Indent--;
                indentedWriter.WriteLine("}");
                
                return writer.ToString();
            }
        }
    }
}