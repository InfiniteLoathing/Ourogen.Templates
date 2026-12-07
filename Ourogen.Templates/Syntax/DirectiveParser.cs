using System;
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.Text;
using Ourogen.Templates.Diagnostics;
using Ourogen.Templates.Diagnostics.Handlers;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Syntax.Nodes;
using Ourogen.Templates.Tokens;

namespace Ourogen.Templates.Syntax
{
    internal ref struct DirectiveParser
    {
        private static readonly Regex EscapeRegex = new Regex(@"\\(.)", RegexOptions.Compiled);
        private RegionLexer _lexer;
        private readonly IDiagnosticHandler _diagnosticHandler;
        
        public DirectiveParser(
            ReadOnlySpan<char> text,
            int filePosition,
            IDiagnosticHandler diagnosticHandler)
        {
            _lexer = new RegionLexer(text, filePosition);
            _diagnosticHandler = diagnosticHandler;
        }

        public bool TryParseDirective(out DirectiveSyntax directiveSyntax)
        {
            if (!this.Accept(TokenKind.At, out var directivePrefix)
                || !this.Expect(TokenKind.String, out var identifier))
            {
                directiveSyntax = null;
                return false;
            }

            if (identifier.CharSpan.LowerInvariantSequenceEqual(Keywords.Remove))
            {
                directiveSyntax = this.ParseRemove(directivePrefix.TextSpan.Start);
                return true;
            }
            
            if (identifier.CharSpan.LowerInvariantSequenceEqual(Keywords.Replace))
            {
                directiveSyntax = this.ParseReplace(directivePrefix.TextSpan.Start);
                return true;
            }

            if (identifier.CharSpan.LowerInvariantSequenceEqual(Keywords.ForEach))
            {
                directiveSyntax = this.ParseForEach(directivePrefix.TextSpan.Start);
                return true;
            }

            if (identifier.CharSpan.LowerInvariantSequenceEqual(Keywords.If))
            {
                directiveSyntax = this.ParseIf(directivePrefix.TextSpan.Start);
                return true;
            }

            _diagnosticHandler.Handle(new InvalidDirectiveDiagnostic(identifier.CharSpan.ToString()),
                identifier.TextSpan);

            directiveSyntax = this.ParseInvalid(directivePrefix.TextSpan.Start);
            return true;
        }

        private RemoveDirectiveSyntax ParseRemove(int start)
        {
            this.Expect(TokenKind.End, out _);
            return new RemoveDirectiveSyntax(TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private ReplaceDirectiveSyntax ParseReplace(int start)
        {
            if (_lexer.Current.Kind == TokenKind.End)
            {
                var span = TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End);
                _diagnosticHandler.Handle(new ExpectedArgumentsDiagnostic(Keywords.Replace), span);
                return new ReplaceDirectiveSyntax(ImmutableArray<ReplacementArgumentSyntax>.Empty, span);
            }
            
            var builder = ImmutableArray.CreateBuilder<ReplacementArgumentSyntax>();

            do
            {
                if (this.TryParseReplacementArgumentSyntax(out var replacement))
                {
                    builder.Add(replacement);
                }
                else
                {
                    _lexer.Next();
                }
            } while (this.Accept(TokenKind.Comma, out _));

            this.Accept(TokenKind.QuotedString, out var replacementText);

            return new ReplaceDirectiveSyntax(
                builder.ToImmutable(),
                TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private bool TryParseReplacementArgumentSyntax(out ReplacementArgumentSyntax replacementArgument)
        {
            var start = _lexer.Current.TextSpan.Start;
            if (!this.TryParseValueAccess(out var valueAccess))
            {
                replacementArgument = null;
                return false;
            }

            if (!this.Accept(TokenKind.Colon, out _))
            {
                replacementArgument = new ReplacementArgumentSyntax(
                    valueAccess,
                    null,
                    valueAccess.TextSpan);
                return true;
            }

            if (!this.TryParseReplacementText(out var replacementText))
            {
                replacementArgument = null;
                return false;
            }
            
            replacementArgument = new ReplacementArgumentSyntax(
                valueAccess,
                replacementText,
                valueAccess.TextSpan);
            return true;
        }

        private ForEachDirectiveSyntax ParseForEach(int start)
        {
            this.TryParseValue(out var iterator);
            
            ReplacementTextSyntax replacementText = null;
            if (iterator.Type == TemplateType.String && this.Accept(TokenKind.Colon, out _))
            {
                this.TryParseReplacementText(out replacementText);
            }
            
            this.Expect(TokenKind.In, out _);
            this.TryParseValueAccess(out var array);
            this.Expect(TokenKind.End, out _);
            return new ForEachDirectiveSyntax(
                iterator,
                replacementText,
                array,
                TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private IfDirectiveSyntax ParseIf(int start)
        {
            var inverted = this.Accept(TokenKind.Not, out _);
            this.TryParseValueAccess(out var condition);
            this.Expect(TokenKind.End, out _);
            return new IfDirectiveSyntax(
                inverted,
                condition,
                TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private InvalidDirectiveSyntax ParseInvalid(int start)
        {
            while (_lexer.Current.Kind != TokenKind.End)
            {
                _lexer.Next();
            }

            return new InvalidDirectiveSyntax(TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private bool Accept(TokenKind kind, out Token token)
        {
            token = _lexer.Current;
            if (token.Kind != kind)
            {
                return false;
            }
            _lexer.Next();
            return true;
        }

        private bool Expect(TokenKind kind, out Token token)
        {
            if (this.Accept(kind, out token))
            {
                return true;
            }
            _diagnosticHandler.Handle(new UnexpectedTokenDiagnostic(token.Kind), token.TextSpan);
            return false;
        }

        private bool TryParseValueAccess(out ValueAccessSyntax valueAccess)
        {
            if (!this.TryParseValue(out var firstPart))
            {
                valueAccess = null;
                return false;
            }

            var valueBuilder = ImmutableArray.CreateBuilder<ValueSyntax>();
            valueBuilder.Add(firstPart);

            while (this.Accept(TokenKind.Dot, out _))
            {
                if (!this.TryParseValue(out var currentPart))
                {
                    valueAccess = null;
                    return false;
                }

                valueBuilder.Add(currentPart);
            }
            
            valueAccess = new ValueAccessSyntax(
                valueBuilder.DrainToImmutable(),
                TextSpan.FromBounds(firstPart.TextSpan.Start, _lexer.Previous.TextSpan.End));
            return true;
        }

        private bool TryParseValue(out ValueSyntax value)
        {
            var start = _lexer.Current.TextSpan.Start;
            var valueType = this.GetValueType();
            if (!this.Expect(TokenKind.String, out var identifierToken))
            {
                value = null;
                return false;
            }
            var identifier = identifierToken.CharSpan.ToString();
            var isArray = this.Accept(TokenKind.Brackets, out _);
            var textSpan = TextSpan.FromBounds(start, _lexer.Current.TextSpan.Start);
            value = new ValueSyntax(valueType, identifier, isArray, textSpan);
            return true;
        }

        private bool TryParseReplacementText(out ReplacementTextSyntax replacementText)
        {
            if (!this.Expect(TokenKind.QuotedString, out var quotedStringToken))
            {
                replacementText = null;
                return false;
            }
            
            var quoteStringValue = 
                EscapeRegex.Replace(quotedStringToken.Slice(1, quotedStringToken.CharSpan.Length - 2).ToString(), "$1");

            replacementText = new ReplacementTextSyntax(quoteStringValue, quotedStringToken.TextSpan);
            return true;
        }

        private TemplateType GetValueType()
        {
            if (this.Accept(TokenKind.Pound, out _))
            {
                return TemplateType.Object;
            }

            if (this.Accept(TokenKind.QuestionMark, out _))
            {
                return TemplateType.Bool;
            }

            return TemplateType.String;
        }
    }
}