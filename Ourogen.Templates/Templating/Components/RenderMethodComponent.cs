using System.CodeDom.Compiler;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Templating.Components
{
    internal class RenderMethodComponent : ITemplateComponent
    {
        private readonly TemplateSyntaxTree _syntaxTree;
        private readonly TemplateSemantics _semantics;

        public RenderMethodComponent(TemplateSyntaxTree syntaxTree, TemplateSemantics semantics)
        {
            _syntaxTree = syntaxTree;
            _semantics = semantics;
        }

        public void Render(IndentedTextWriter writer)
        {
            new Walker(writer, _semantics).Walk(_syntaxTree);
        }

        private class Walker : TemplateSyntaxWalker
        {
            private readonly IndentedTextWriter _writer;
            private int _removeNesting = 0;

            public Walker(IndentedTextWriter writer, TemplateSemantics semantics)
            {
                _writer = writer;
            }

            protected override void EnterRemoveDirective(RemoveDirectiveSyntax removeDirective)
            {
                _removeNesting++;
            }

            protected override void ExitRemoveDirective(RemoveDirectiveSyntax removeDirective)
            {
                _removeNesting--;
            }


            protected override void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }
                
                
            }

            protected override void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective)
            {
                if (!this.ShouldRenderNode())
                {
                    return;
                }
                
            }

            private bool ShouldRenderNode()
            {
                return _removeNesting == 0;
            }
        }
    }
}