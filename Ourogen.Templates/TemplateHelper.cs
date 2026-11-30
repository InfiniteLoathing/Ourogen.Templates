using System;
using System.IO;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Ourogen.Templates
{
    // current: rename this
    internal static class TemplateHelper
    {
        private const string FileExtension = ".ogt.cs";
        
        public static bool IsTemplate(AdditionalText additionalText) => 
            additionalText.Path.EndsWith(FileExtension, StringComparison.OrdinalIgnoreCase);
        
        public static bool IsTemplate(SyntaxTree syntaxTree) => 
            syntaxTree.FilePath.EndsWith(FileExtension, StringComparison.OrdinalIgnoreCase);
        
        public static bool IsTemplate(SyntaxNode syntaxNode, CancellationToken _ = default) =>
            syntaxNode.IsKind(SyntaxKind.CompilationUnit)
            && syntaxNode.SyntaxTree.FilePath.EndsWith(FileExtension, StringComparison.OrdinalIgnoreCase);

        public static string GetFileNameWithoutExtension(string fileName)
        {
            return fileName.EndsWith(FileExtension)
                ? fileName.Substring(0, fileName.Length - FileExtension.Length)
                : fileName;
        }
    }
}