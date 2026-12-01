using System.CodeDom.Compiler;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Rendering;
using Ourogen.Templates.Rendering.Components;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax;
using Ourogen.Templates.Syntax.Nodes;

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
                var syntaxTree = TemplateSyntaxTreeBuilder.Build(root, diagnosticHandler, context.CancellationToken);
                var semantics = TemplateSemanticBinder.Bind(syntaxTree, diagnosticHandler, context.CancellationToken);

                var fileName = Path.GetFileName(root.SyntaxTree.FilePath);
                // current: filter out invalid characters
                var rendererName = TemplateHelper.GetFileNameWithoutExtension(fileName) + "Renderer";
                var objectComponent = ObjectDefinitionComponent.CreateFromValue(semantics.TemplateValuesSymbol);

                var templateValuesRender = TemplateComponentRenderer.Render(
                    RenderingConstants.TemplatingNamespace,
                    rendererName,
                    objectComponent);
                
                context.AddSource($"{fileName} (Values).g.cs", templateValuesRender);

                if (diagnosticHandler.SkipTextProcessing)
                {

                    var methodStubRender = TemplateComponentRenderer.Render(
                        RenderingConstants.TemplatingNamespace,
                        rendererName,
                        RenderMethodStubComponent.Instance);
                
                    context.AddSource($"{fileName} (Render).g.cs", methodStubRender);
                }
                else
                {
                    var methodComponent = new RenderMethodComponent(syntaxTree, semantics);

                    var methodRender = TemplateComponentRenderer.Render(
                        RenderingConstants.TemplatingNamespace,
                        rendererName,
                        methodComponent);
                
                    context.AddSource($"{fileName} (Render).g.cs", methodRender);
                }
                
                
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

                var syntaxTree = TemplateSyntaxTreeBuilder.Build(root, diagnosticHandler, context.CancellationToken);
                var semantics = TemplateSemanticBinder.Bind(syntaxTree, diagnosticHandler, context.CancellationToken);
            }
            catch (InvalidTemplateException)
            {
            }
        }
        
    }
}