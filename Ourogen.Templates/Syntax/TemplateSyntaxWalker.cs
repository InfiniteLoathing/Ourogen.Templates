using System;
using System.Collections.Generic;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Syntax
{
    internal abstract class TemplateSyntaxWalker<TState>
    {
        protected class Context
        {
            private readonly HashSet<TemplateSyntaxNode> _skippedSubtreeRoots;
            
            public Context(HashSet<TemplateSyntaxNode> skippedSubtreeRoots, TState state)
            {
                this.State = state;
                _skippedSubtreeRoots = skippedSubtreeRoots;
            }
            
            public TState State { get; }

            public void SkipChildren(TemplateSyntaxNode node)
            {
                _skippedSubtreeRoots.Add(node);
            }
        }
        
        public void Walk(TemplateSyntaxTree templateSyntaxTree, TState data)
        {
            var skippedSubtreeRoots = new HashSet<TemplateSyntaxNode>();
            var context = new Context(skippedSubtreeRoots, data);
            var parentStack = new Stack<TemplateSyntaxNode>();
            TemplateSyntaxNode current = templateSyntaxTree;

            while (current != null)
            {
                if (current is TemplateSyntaxContainerNode currentContainer)
                {
                    this.EnterNode(current, context);

                    if (currentContainer.FirstChild != null
                        && !skippedSubtreeRoots.Contains(currentContainer))
                    {
                        parentStack.Push(current);
                        current = currentContainer.FirstChild;
                        continue;
                    }

                    this.ExitNode(current, context);
                }
                else
                {
                    this.VisitNode(current, context);
                }


                while (current.NextSibling == null && parentStack.Count > 0)
                {
                    this.ExitNode(parentStack.Pop(), context);
                    current = current.Parent;
                }

                current = current.NextSibling;
            }
        }
                
        private void EnterNode(TemplateSyntaxNode templateSyntaxNode, Context context)
        {
            switch (templateSyntaxNode.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Tree:
                    this.EnterRootNode((TemplateSyntaxTree)templateSyntaxNode, context);
                    break;
                case TemplateSyntaxNodeKind.Directive:
                    this.EnterDirectiveNode((DirectiveSyntax)templateSyntaxNode, context);
                    break;
                case TemplateSyntaxNodeKind.Text:
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void EnterDirectiveNode(DirectiveSyntax directiveSyntax, Context context)
        {
            switch (directiveSyntax.DirectiveKind)
            {
                case DirectiveKind.Remove:
                    this.EnterRemoveDirective((RemoveDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.Replace:
                    this.EnterReplaceDirective((ReplaceDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.ForEach:
                    this.EnterForEachDirective((ForEachDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.If:
                    this.EnterIfDirective((IfDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.Invalid:
                    this.EnterInvalidDirective((InvalidDirectiveSyntax)directiveSyntax, context);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void EnterRootNode(TemplateSyntaxTree templateSyntaxTree, Context context) { }

        protected virtual void EnterRemoveDirective(RemoveDirectiveSyntax removeDirective, Context context) { }

        protected virtual void EnterReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context) { }

        protected virtual void EnterForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context) { }

        protected virtual void EnterIfDirective(IfDirectiveSyntax ifDirective, Context context) { }

        protected virtual void EnterInvalidDirective(InvalidDirectiveSyntax invalidDirective, Context context) { }

        private void ExitNode(TemplateSyntaxNode templateSyntaxNode, Context context)
        {
            switch (templateSyntaxNode.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Tree:
                    this.ExitRootNode((TemplateSyntaxTree)templateSyntaxNode, context);
                    break;
                case TemplateSyntaxNodeKind.Directive:
                    this.ExitDirectiveNode((DirectiveSyntax)templateSyntaxNode, context);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ExitDirectiveNode(DirectiveSyntax directiveSyntax, Context context)
        {
            switch (directiveSyntax.DirectiveKind)
            {
                case DirectiveKind.Remove:
                    this.ExitRemoveDirective((RemoveDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.Replace:
                    this.ExitReplaceDirective((ReplaceDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.ForEach:
                    this.ExitForEachDirective((ForEachDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.If:
                    this.ExitIfDirective((IfDirectiveSyntax)directiveSyntax, context);
                    break;
                case DirectiveKind.Invalid:
                    this.ExitInvalidDirective((InvalidDirectiveSyntax)directiveSyntax, context);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void ExitRootNode(TemplateSyntaxTree templateSyntaxTree, Context context) { }

        protected virtual void ExitRemoveDirective(RemoveDirectiveSyntax removeDirective, Context context) { }

        protected virtual void ExitReplaceDirective(ReplaceDirectiveSyntax replaceDirective, Context context) { }

        protected virtual void ExitForEachDirective(ForEachDirectiveSyntax forEachDirective, Context context) { }

        protected virtual void ExitIfDirective(IfDirectiveSyntax ifDirective, Context context) { }

        protected virtual void ExitInvalidDirective(InvalidDirectiveSyntax invalidDirective, Context context) { }

        private void VisitNode(TemplateSyntaxNode templateSyntax, Context context)
        {
            switch (templateSyntax.SyntaxNodeKind)
            {
                case TemplateSyntaxNodeKind.Text:
                    this.VisitTextDirective((TextSyntax)templateSyntax, context);
                    break;
                case TemplateSyntaxNodeKind.Tree:
                case TemplateSyntaxNodeKind.Directive:
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void VisitTextDirective(TextSyntax text, Context context) { }
    }
}