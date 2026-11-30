using System.Collections.Generic;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Diagnostics.Handlers
{
    internal interface IDiagnosticHandler
    {
        bool SkipTextProcessing { get; }
        
        void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan);
        
        void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan, IEnumerable<TextSpan> additionalTextSpans);
    }
}