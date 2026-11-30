using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Syntax;

namespace Ourogen.Templates
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class Analyzer : DiagnosticAnalyzer
    {
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => DiagnosticDescriptors.All;

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxTreeAction(AnalyzeSyntaxTree);
            context.RegisterAdditionalFileAction(AnalyzeTemplate);
        }

        private static void AnalyzeSyntaxTree(SyntaxTreeAnalysisContext context)
        {
            if (!TemplateHelper.IsTemplate(context.Tree))
            {
                return;
            }
            
            if (!context.Tree.TryGetRoot(out var root))
            {
                return;
            }
            
            try
            {
                // current: output to shared function between compile/additional file or even between analyzer/generator
                var diagnosticHandler = new AnalyzerSyntaxTreeDiagnosticHandler(context.Tree, context.ReportDiagnostic);
                var visitor = new TemplateSyntaxTreeBuilder(diagnosticHandler, context.CancellationToken);
                visitor.Visit(root);
            }
            catch (InvalidTemplateException)
            {
            }
        }

        private static void AnalyzeTemplate(AdditionalFileAnalysisContext context)
        {
            if (!TemplateHelper.IsTemplate(context.AdditionalFile))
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

            if (!RootValidator.RegionsAreValid(root))
            {
                return;
            }

            var diagnosticHandler = new AnalyzerAdditionalFileDiagnosticHandler(
                context.AdditionalFile.Path,
                sourceText,
                context.ReportDiagnostic);
            
            
            try
            {
                // current: output to shared function between compile/additional file or even between analyzer/generator
                var visitor = new TemplateSyntaxTreeBuilder(diagnosticHandler, context.CancellationToken);
                visitor.Visit(root);
            }
            catch (InvalidTemplateException)
            {
            }
        }
    }
}