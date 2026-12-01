using System.Linq;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Replacements
{
    internal static class ReplacementHelper
    {
        public static string GetReplacementText(ValueSyntax replaceValue)
        {
            return replaceValue.ReplacementText?.Value ?? replaceValue.ValueParts.Last().Identifier;
        }
    }
}