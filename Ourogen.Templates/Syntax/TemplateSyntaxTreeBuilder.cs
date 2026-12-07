using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Syntax
{
    internal class TemplateSyntaxTreeBuilder
    {
        public static TemplateSyntaxTree Build(
            SyntaxNode root,
            IDiagnosticHandler diagnosticHandler,
            CancellationToken cancellationToken)
        {
            var walker = new Walker(diagnosticHandler, cancellationToken);
            walker.Visit(root);
            return walker.SyntaxTree;
        }

        private class Walker : CSharpSyntaxWalker
        {
            private TemplateSyntaxContainerNode _currentNode;
            private readonly Stack<bool> _regionIsDirective = new Stack<bool>();
            private int _unprocessedTextStart = 0;
            private readonly IDiagnosticHandler _diagnosticHandler;
            private readonly CancellationToken _cancellationToken;

            public TemplateSyntaxTree SyntaxTree { get; private set; }

            public Walker(IDiagnosticHandler diagnosticHandler, CancellationToken cancellationToken)
                : base(SyntaxWalkerDepth.StructuredTrivia)
            {
                _diagnosticHandler = diagnosticHandler;
                _cancellationToken = cancellationToken;
            }

            public override void VisitCompilationUnit(CompilationUnitSyntax node)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                this.SyntaxTree = new TemplateSyntaxTree(new TextSpan(0, node.SyntaxTree.Length));
                _currentNode = this.SyntaxTree;

                base.VisitCompilationUnit(node);

                if (_currentNode != this.SyntaxTree)
                {
                    throw new InvalidTemplateException("TemplateWalker completed with open region");
                }

                this.ProcessText(node.SyntaxTree, node.SyntaxTree.Length);
            }

            public override void VisitRegionDirectiveTrivia(RegionDirectiveTriviaSyntax node)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                var regionTextTrivia = node.EndOfDirectiveToken.LeadingTrivia;

                if (regionTextTrivia.Count == 0)
                {
                    _regionIsDirective.Push(false);
                    return;
                }

                var parser = new DirectiveParser(
                    text: regionTextTrivia.ToFullString().AsSpan(),
                    filePosition: regionTextTrivia.First().GetLocation().SourceSpan.Start,
                    diagnosticHandler: _diagnosticHandler);

                if (!parser.TryParseDirective(out var directiveSyntax))
                {
                    _regionIsDirective.Push(false);
                    return;
                }

                var directiveLineSpan = GetLineSpan(node);
                this.ProcessText(node.SyntaxTree, directiveLineSpan.Start);
                _unprocessedTextStart = directiveLineSpan.End;

                _regionIsDirective.Push(true);
                _currentNode.AddChild(directiveSyntax);
                _currentNode = directiveSyntax;
            }

            public override void VisitEndRegionDirectiveTrivia(EndRegionDirectiveTriviaSyntax node)
            {
                _cancellationToken.ThrowIfCancellationRequested();

                var directiveIsEnding = _regionIsDirective.Pop();

                if (!directiveIsEnding)
                {
                    return;
                }

                var directiveLineSpan = GetLineSpan(node);

                this.ProcessText(node.SyntaxTree, directiveLineSpan.Start);

                _currentNode = _currentNode.Parent;

                _unprocessedTextStart = directiveLineSpan.End;
            }

            private void ProcessText(SyntaxTree syntaxTree, int end)
            {
                if (_diagnosticHandler.SkipTextProcessing)
                {
                    return;
                }

                if (_unprocessedTextStart == end)
                {
                    return;
                }

                var textSpan = TextSpan.FromBounds(_unprocessedTextStart, end);
                _currentNode.AddChild(new TextSyntax(syntaxTree.GetText().ToString(textSpan), textSpan));
                _unprocessedTextStart = end;
            }

            private static TextSpan GetLineSpan(DirectiveTriviaSyntax node) =>
                node.SyntaxTree.GetText().Lines.Single(a => a.Span.Contains(node.Span)).SpanIncludingLineBreak;
        }
    }
}