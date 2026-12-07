using System;

namespace Ourogen.Templates.Extensions
{
    internal static class TemplateValueExtensions
    {
        public static bool ValueMatches(this IHasTemplateValueType value, IHasTemplateValueType other)
        {
            return value.Type == other.Type && value.IsArray == other.IsArray;
        }
        
        public static string ToDiagnosticTypeName(this IHasTemplateValueType valueDefinition)
        {
            return valueDefinition.IsArray
                ? valueDefinition.Type.ToDiagnosticTypeName() + "[]"
                : valueDefinition.Type.ToDiagnosticTypeName();
        }
    }
}