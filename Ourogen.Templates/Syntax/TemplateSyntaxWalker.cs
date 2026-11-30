using System;
using System.Collections.Generic;
using System.Linq;
using Ourogen.Templates.Syntax.Nodes;
using Ourogen.Templates.Templating;

namespace Ourogen.Templates.Syntax
{
    internal abstract class TemplateSyntaxWalker
    {
        public void Walk(TemplateSyntaxTree templateSyntaxTree)
        {
            var parentStack = new Stack<TemplateSyntaxNode>();
            TemplateSyntaxNode current = templateSyntaxTree;

            while (current != null)
            {
                if (current is TemplateSyntaxContainerNode currentContainer)
                {
                    this.EnterNode(current);

                    if (currentContainer.FirstChild != null)
                    {
                        parentStack.Push(current);
                        current = currentContainer.FirstChild;
                        continue;
                    }

                    this.ExitNode(current);
                }
                else
                {
                    this.VisitNode(current);
                }


                while (current.NextSibling == null && parentStack.Count > 0)
                {
                    this.ExitNode(parentStack.Pop());
                    current = current.Parent;
                }

                current = current.NextSibling;
            }
        }
                
        private void EnterNode(TemplateSyntaxNode templateSyntaxNode)
        {
            switch (templateSyntaxNode.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Tree:
                    this.EnterRootNode((TemplateSyntaxTree)templateSyntaxNode);
                    break;
                case TemplateSyntaxNodeKind.Directive:
                    this.EnterDirectiveNode((DirectiveSyntax)templateSyntaxNode);
                    break;
                case TemplateSyntaxNodeKind.Text:
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void EnterDirectiveNode(DirectiveSyntax directiveSyntax)
        {
            switch (directiveSyntax.DirectiveKind)
            {
                case DirectiveKind.Remove:
                    this.EnterRemoveDirective((RemoveDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.Replace:
                    this.EnterReplaceDirective((ReplaceDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.ForEach:
                    this.EnterForEachDirective((ForEachDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.If:
                    this.EnterIfDirective((IfDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.Invalid:
                    this.EnterInvalidDirective((InvalidDirectiveSyntax)directiveSyntax);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void EnterRootNode(TemplateSyntaxTree templateSyntaxTree) { }

        protected virtual void EnterRemoveDirective(RemoveDirectiveSyntax removeDirective) { }

        protected virtual void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective) { }

        protected virtual void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective) { }

        protected virtual void EnterIfDirective(IfDirectiveSyntax ifDirective) { }

        protected virtual void EnterInvalidDirective(InvalidDirectiveSyntax invalidDirective) { }

        private void ExitNode(TemplateSyntaxNode templateSyntaxNode)
        {
            switch (templateSyntaxNode.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Tree:
                    this.ExitRootNode((TemplateSyntaxTree)templateSyntaxNode);
                    break;
                case TemplateSyntaxNodeKind.Directive:
                    this.ExitDirectiveNode((DirectiveSyntax)templateSyntaxNode);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ExitDirectiveNode(DirectiveSyntax directiveSyntax)
        {
            switch (directiveSyntax.DirectiveKind)
            {
                case DirectiveKind.Remove:
                    this.ExitRemoveDirective((RemoveDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.Replace:
                    this.ExitReplaceDirective((ReplaceDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.ForEach:
                    this.ExitForEachDirective((ForEachDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.If:
                    this.ExitIfDirective((IfDirectiveSyntax)directiveSyntax);
                    break;
                case DirectiveKind.Invalid:
                    this.ExitInvalidDirective((InvalidDirectiveSyntax)directiveSyntax);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void ExitRootNode(TemplateSyntaxTree templateSyntaxTree) { }

        protected virtual void ExitRemoveDirective(RemoveDirectiveSyntax removeDirective) { }

        protected virtual void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective) { }

        protected virtual void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective) { }

        protected virtual void ExitIfDirective(IfDirectiveSyntax ifDirective) { }

        protected virtual void ExitInvalidDirective(InvalidDirectiveSyntax invalidDirective) { }

        private void VisitNode(TemplateSyntaxNode templateSyntax)
        {
            switch (templateSyntax.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Text:
                    this.VisitTextDirective((TextSyntax)templateSyntax);
                    break;
                case TemplateSyntaxNodeKind.Tree:
                case TemplateSyntaxNodeKind.Directive:
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void VisitTextDirective(TextSyntax text) { }
    }
}