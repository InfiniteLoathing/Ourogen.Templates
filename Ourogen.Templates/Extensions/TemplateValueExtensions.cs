using System;

namespace Ourogen.Templates.Extensions
{
    internal static class TemplateValueExtensions
    {
        public static bool ValueMatches(this ITemplateValue value, ITemplateValue other)
        {
            return value.Type == other.Type && value.IsArray == other.IsArray;
        }
        
        public static string ToPropertyTypeName(this ITemplateValue valueDefinition)
        {
            switch (valueDefinition.Type)
            {
                case TemplateValueType.String:
                    return valueDefinition.IsArray ? "string[]" : "string";
                case TemplateValueType.Bool:
                    return valueDefinition.IsArray ? "bool[]" : "bool";
                case TemplateValueType.Object:
                    return valueDefinition.IsArray ? "Object[]" : "Object";
                default:
                    throw new ArgumentOutOfRangeException(nameof(valueDefinition.Type), valueDefinition.Type, null);
            }
        }
        
        public static string ToDiagnosticTypeName(this ITemplateValue valueDefinition)
        {
            switch (valueDefinition.Type)
            {
                case TemplateValueType.String:
                    return valueDefinition.IsArray ? "String[]" : "String";
                case TemplateValueType.Bool:
                    return valueDefinition.IsArray ? "Boolean[]" : "Boolean";
                case TemplateValueType.Object:
                    return valueDefinition.IsArray ? "Object[]" : "Object";
                default:
                    throw new ArgumentOutOfRangeException(nameof(valueDefinition.Type), valueDefinition.Type, null);
            }
        }
    }
}