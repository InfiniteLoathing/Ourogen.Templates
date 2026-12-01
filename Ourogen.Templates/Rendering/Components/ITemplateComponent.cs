using System.CodeDom.Compiler;

namespace Ourogen.Templates.Rendering.Components
{
    internal interface ITemplateComponent
    {
        void Render(IndentedTextWriter writer);
    }
}