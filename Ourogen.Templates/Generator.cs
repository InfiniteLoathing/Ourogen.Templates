using System.CodeDom.Compiler;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;
using Ourogen.Templates.Templating;
using Ourogen.Templates.Templating.Renderers;

namespace Ourogen.Templates
{
    [Generator]
    public class Generator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var syntaxTreeTemplates = context.SyntaxProvider
                .CreateSyntaxProvider(TemplateHelper.IsTemplate, (x, _) => x.Node);
            var additionalTextTemplates = context.AdditionalTextsProvider.Where(TemplateHelper.IsTemplate);

            context.RegisterSourceOutput(additionalTextTemplates, WriteTemplate);
            context.RegisterSourceOutput(syntaxTreeTemplates, WriteTemplate);
        }

        private static void WriteTemplate(SourceProductionContext context, SyntaxNode root)
        {
            if (!RootValidator.RegionsAreValid(root))
            {
                return;
            }

            try
            {
                // current: output to shared function between compile/additional file or even between analyzer/generator
                var diagnosticHandler = new GeneratorDiagnosticHandler();
                var syntaxTreeBuilder = new TemplateSyntaxTreeBuilder(diagnosticHandler, context.CancellationToken);
                syntaxTreeBuilder.Visit(root);
                var syntaxTree = syntaxTreeBuilder.SyntaxTree;
                var binder = new TemplateSemanticBinder(diagnosticHandler, context.CancellationToken);
                binder.Walk(syntaxTree);

                var fileName = Path.GetFileName(root.SyntaxTree.FilePath);
                // current: filter out invalid characters
                var rendererName = TemplateHelper.GetFileNameWithoutExtension(fileName);
                var objectDefinition = ObjectDefinition.CreateFromValue(binder.TemplateValuesType);

                var templateValuesRender = TemplateValuesRenderer.Render(
                    TemplatingConstants.TemplatingNamespace,
                    rendererName,
                    objectDefinition);
                
                context.AddSource($"{fileName} (Values).g.cs", templateValuesRender);
            }
            catch (InvalidTemplateException)
            {
            }
        }

        private static void WriteTemplate(SourceProductionContext context, AdditionalText template)
        {
            var sourceText = template.GetText(context.CancellationToken);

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
            
            try
            {
                // current: output to shared function between compile/additional file or even between analyzer/generator
                var diagnosticHandler = new GeneratorDiagnosticHandler();
                var syntaxTreeBuilder = new TemplateSyntaxTreeBuilder(diagnosticHandler, context.CancellationToken);
                syntaxTreeBuilder.Visit(root);
                var syntaxTree = syntaxTreeBuilder.SyntaxTree;
                var binder = new TemplateSemanticBinder(diagnosticHandler, context.CancellationToken);
                binder.Walk(syntaxTree);
            }
            catch (InvalidTemplateException)
            {
            }
        }
        
    }
}