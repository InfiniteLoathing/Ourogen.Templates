using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Replacements
{
    internal class ReplacementMatcher
    {
        private readonly Stack<ImmutableArray<Replacement>> _delimiterHierarchy =
            new Stack<ImmutableArray<Replacement>>();
        private readonly Dictionary<string, string> _matches = new Dictionary<string, string>();
        private bool _matchesNeedRecalculation;
        private Regex _expression;

        public void PushDelimiters(ImmutableArray<Replacement> newDelimiters)
        {
            _delimiterHierarchy.Push(newDelimiters);
            _expression = null;
            _matchesNeedRecalculation = true;
        }

        public void PopDelimiters()
        {
            _delimiterHierarchy.Pop();
            _expression = null;
            _matchesNeedRecalculation = true;
        }

        public IEnumerable<ReplacementMatch> Match(string @string, int offset = 0)
        {
            if (_delimiterHierarchy.Count == 0)
            {
                yield break;
            }
            
            if (_expression == null)
            {
                _expression = this.CalculateExpression();
            }

            var matches = _expression.Matches(@string);

            if (matches.Count == 0)
            {
                yield break;
            }

            if (_matchesNeedRecalculation)
            {
                this.RecalculateMatches();
                _matchesNeedRecalculation = false;
            }

            foreach (Match match in matches)
            {
                yield return new ReplacementMatch(
                    new TextSpan(match.Index + offset, match.Length), _matches[match.Value]);
            }
        }

        private Regex CalculateExpression()
        {
            var delimitersPattern = string.Join("|",
                _delimiterHierarchy.Select(arr => string.Join("|",
                    arr.Select(str => Regex.Escape(str.String)))));
            
            return new Regex($"({delimitersPattern})");
        }

        private void RecalculateMatches()
        {
            foreach (var array in _delimiterHierarchy)
            foreach (var str in array)
            {
                if (_matches.ContainsKey(str.String))
                {
                    continue;
                }
                
                _matches.Add(str.String, str.Access);
            }
        }
    }
}