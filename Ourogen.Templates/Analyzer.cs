using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax;

namespace Ourogen.Templates
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class Analyzer : DiagnosticAnalyzer
    {
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Descriptors.All;

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxTreeAction(AnalyzeSyntaxTree);
            context.RegisterAdditionalFileAction(AnalyzeAdditionalFile);
        }

        private static void AnalyzeSyntaxTree(SyntaxTreeAnalysisContext context)
        {
            if (!TemplateFileHelper.IsTemplate(context.Tree))
            {
                return;
            }
            
            if (!context.Tree.TryGetRoot(out var root))
            {
                return;
            }

            var diagnosticHandler = new AnalyzerSyntaxTreeDiagnosticHandler(
                context.Tree,
                context.ReportDiagnostic);
            
            AnalyzeTemplate(root, diagnosticHandler, context.CancellationToken);
        }

        private static void AnalyzeAdditionalFile(AdditionalFileAnalysisContext context)
        {
            if (!TemplateFileHelper.IsTemplate(context.AdditionalFile))
            {
                return;
            }

            var sourceText = context.AdditionalFile.GetText(context.CancellationToken);

            if (sourceText is null)
            {
                return;
            }

            if (!CSharpSyntaxTree
                    .ParseText(sourceText, cancellationToken: context.CancellationToken)
                    .TryGetRoot(out var root))
            {
                return;
            }

            var diagnosticHandler = new AnalyzerAdditionalFileDiagnosticHandler(
                context.AdditionalFile.Path,
                sourceText,
                context.ReportDiagnostic);
            
            AnalyzeTemplate(root, diagnosticHandler, context.CancellationToken);
        }

        private static void AnalyzeTemplate(
            SyntaxNode root,
            IDiagnosticHandler diagnosticHandler,
            CancellationToken cancellationToken)
        {

            if (!RootValidator.RegionsAreValid(root))
            {
                return;
            }
            
            try
            {
                var syntaxTree = TemplateSyntaxTreeBuilder.Build(root, diagnosticHandler, cancellationToken);
                var semantics = TemplateSemanticBinder.Bind(syntaxTree, diagnosticHandler, cancellationToken);
                ReplacementHighlighter.HighlightReplacements(syntaxTree, semantics, diagnosticHandler);
            }
            catch (InvalidTemplateException)
            {
            }
        }
    }
}