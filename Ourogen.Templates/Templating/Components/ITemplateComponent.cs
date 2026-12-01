using System.CodeDom.Compiler;

namespace Ourogen.Templates.Templating.Components
{
    internal interface ITemplateComponent
    {
        void Render(IndentedTextWriter writer);
    }
}