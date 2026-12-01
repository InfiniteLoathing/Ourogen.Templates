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
                return new ReplaceDirectiveSyntax(ImmutableArray<ValueSyntax>.Empty, span);
            }
            
            var builder = ImmutableArray.CreateBuilder<ValueSyntax>();

            if (this.TryParseValue(out var first))
            {
                builder.Add(first);
            }
            else
            {
                _lexer.Next();
            }

            while (_lexer.Current.Kind != TokenKind.End)
            {
                if (!this.Expect(TokenKind.Comma, out _))
                {
                    _lexer.Next();
                    continue;
                }

                if (this.TryParseValue(out var additional))
                {
                    builder.Add(additional);
                }
                else
                {
                    _lexer.Next();
                }
            }

            return new ReplaceDirectiveSyntax(
                builder.ToImmutable(),
                TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private ForEachDirectiveSyntax ParseForEach(int start)
        {
            this.TryParseValue(out var iterator);
            this.Expect(TokenKind.In, out _);
            this.TryParseValue(out var array);
            this.Expect(TokenKind.End, out _);
            return new ForEachDirectiveSyntax(
                iterator,
                array,
                TextSpan.FromBounds(start, _lexer.Previous.TextSpan.End));
        }

        private IfDirectiveSyntax ParseIf(int start)
        {
            var inverted = this.Accept(TokenKind.Not, out _);
            this.TryParseValue(out var condition);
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

        private bool TryParseValue(out ValueSyntax value)
        {
            if (!this.TryParseValuePart(out var firstPart))
            {
                value = null;
                return false;
            }

            var valueBuilder = ImmutableArray.CreateBuilder<ValuePartSyntax>();
            valueBuilder.Add(firstPart);

            while (this.Accept(TokenKind.Dot, out _))
            {
                if (!this.TryParseValuePart(out var currentPart))
                {
                    value = null;
                    return false;
                }

                valueBuilder.Add(currentPart);
            }

            QuotedStringSyntax replacement = null;
            if (this.Accept(TokenKind.Colon, out _))
            {
                if (!this.TryParseQuotedString(out replacement))
                {
                    value = null;
                    return false;
                }
            }
            
            value = new ValueSyntax(
                valueBuilder.DrainToImmutable(),
                replacement,
                TextSpan.FromBounds(firstPart.TextSpan.Start, _lexer.Previous.TextSpan.End));
            return true;
        }

        private bool TryParseValuePart(out ValuePartSyntax valuePart)
        {
            var start = _lexer.Current.TextSpan.Start;
            var valueType = this.GetValueType();
            if (!this.Expect(TokenKind.String, out var identifierToken))
            {
                valuePart = null;
                return false;
            }
            var identifier = identifierToken.CharSpan.ToString();
            var isArray = this.Accept(TokenKind.Brackets, out _);
            var textSpan = TextSpan.FromBounds(start, _lexer.Current.TextSpan.Start);
            valuePart = new ValuePartSyntax(valueType, identifier, isArray, textSpan);
            return true;
        }

        private bool TryParseQuotedString(out QuotedStringSyntax quotedString)
        {
            if (!this.Expect(TokenKind.QuotedString, out var quotedStringToken))
            {
                quotedString = null;
                return false;
            }
            
            var quoteStringValue = 
                EscapeRegex.Replace(quotedStringToken.Slice(1, quotedStringToken.CharSpan.Length - 2).ToString(), "$1");

            quotedString = new QuotedStringSyntax(quoteStringValue, quotedStringToken.TextSpan);
            return true;
        }

        private TemplateValueType GetValueType()
        {
            if (this.Accept(TokenKind.Pound, out _))
            {
                return TemplateValueType.Object;
            }

            if (this.Accept(TokenKind.QuestionMark, out _))
            {
                return TemplateValueType.Bool;
            }

            return TemplateValueType.String;
        }
    }
}