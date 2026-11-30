using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Diagnostics.Handlers
{
    internal class AnalyzerSyntaxTreeDiagnosticHandler : IDiagnosticHandler
    {
        private readonly SyntaxTree _syntaxTree;
        private readonly Action<Diagnostic> _reportDiagnostic;

        public AnalyzerSyntaxTreeDiagnosticHandler(SyntaxTree syntaxTree, Action<Diagnostic> reportDiagnostic)
        {
            _syntaxTree = syntaxTree;
            _reportDiagnostic = reportDiagnostic;
        }

        public bool SkipTextProcessing => false;
        
        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan)
        {
            _reportDiagnostic(diagnostic.CreateDiagnostic(_syntaxTree.GetLocation(textSpan)));
        }

        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan, IEnumerable<TextSpan> additionalTextSpans)
        {
            _reportDiagnostic(
                diagnostic.CreateDiagnostic(
                    _syntaxTree.GetLocation(textSpan),
                    additionalTextSpans.Select(x => _syntaxTree.GetLocation(x))));
        }
    }
}