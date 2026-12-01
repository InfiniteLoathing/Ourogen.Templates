using System;
using System.CodeDom.Compiler;

namespace Ourogen.Templates.Templating.Components
{
    internal class RenderMethodStubComponent : ITemplateComponent
    {
        public static RenderMethodStubComponent Instance { get; } = new RenderMethodStubComponent();

        public void Render(IndentedTextWriter writer)
        {
            writer.WriteLine("public static string Render()");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine(
                "throw new System.InvalidOperationException(\"Render method generated stub due to template errors\");");
            writer.Indent--;
            writer.WriteLine("}");
            writer.WriteLine("public static string Render(TemplateValuesBase values)");
            writer.WriteLine("{");
            writer.Indent++;
            writer.WriteLine(
                "throw new System.InvalidOperationException(\"Render method generated stub due to template errors\");");
            writer.Indent--;
            writer.WriteLine("}");
        }
    }
}