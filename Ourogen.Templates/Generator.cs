using System.CodeDom.Compiler;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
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
            var syntaxTreeStrings = context.SyntaxProvider
                .CreateSyntaxProvider(
                    TemplateFileHelper.IsTemplate,
                    (x, c) => (FilePath: x.Node.SyntaxTree.FilePath, Text: x.Node.ToFullString()));
            
            var additionalTextStrings = context.AdditionalTextsProvider
                .Where(TemplateFileHelper.IsTemplate)
                .Select((x, c) => (FilePath: x.Path, Text: x.GetText()?.ToString()))
                .Where(x => x.Text != null);

            context.RegisterSourceOutput(additionalTextStrings, WriteTemplate);
            context.RegisterSourceOutput(syntaxTreeStrings, WriteTemplate);
        }

        private static void WriteTemplate(SourceProductionContext context, (string FilePath, string Text) templateData)
        {
            if (!CSharpSyntaxTree
                    .ParseText(templateData.Text, cancellationToken: context.CancellationToken)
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
                var diagnosticHandler = new GeneratorDiagnosticHandler();
                var syntaxTree = TemplateSyntaxTreeBuilder.Build(root, diagnosticHandler, context.CancellationToken);
                var semantics = TemplateSemanticBinder.Bind(syntaxTree, diagnosticHandler, context.CancellationToken);

                var fileName = Path.GetFileName(templateData.FilePath);
                var rendererName = TemplateFileHelper.GetFileNameWithoutExtension(fileName) + "Renderer";
                var objectComponent = ObjectDefinitionComponent.CreateFromValue(semantics.TemplateValuesSymbol);
                
                if (semantics.TemplateValuesSymbol.Properties.Count > 0)
                {
                    var templateValuesRender = TemplateComponentRenderer.Render(
                        RenderingConstants.TemplatingNamespace,
                        rendererName,
                        objectComponent);
                    
                    context.AddSource($"{fileName} (Values).g.cs", templateValuesRender);
                }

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
        
    }
}