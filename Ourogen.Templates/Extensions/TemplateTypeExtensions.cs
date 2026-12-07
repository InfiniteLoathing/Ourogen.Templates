using System;

namespace Ourogen.Templates.Extensions
{
    internal static class TemplateTypeExtensions
    {
        public static string ToDiagnosticTypeName(this TemplateType type)
        {
            switch (type)
            {
                case TemplateType.String:
                    return "String";
                case TemplateType.Bool:
                    return "Boolean";
                case TemplateType.Object:
                    return "Object";
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
}