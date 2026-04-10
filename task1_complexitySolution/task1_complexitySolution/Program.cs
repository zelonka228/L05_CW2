using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1_complexitySolution
{
    internal class Program
    {
        // Task 1: Complexity
        // Що зробити:
        // 1) Спростити Validate (розбити на кроки).
        // 2) Порахувати Cyclomatic/Cognitive до і після.
        // 3) Додати quality gate.

        static void Main(string[] args)
        {
            var checker = new TextChecker();
            Console.WriteLine(checker.Validate("ab1!"));
            Console.WriteLine(checker.Validate("abawdawdawdawd1!"));
            Console.WriteLine(checker.Validate("abwaddddddddddddddddddddddddddddddddddddadwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww"));
            Console.WriteLine(checker.Validate("!11611621!!"));
            Console.WriteLine(checker.Validate(" "));
            Console.WriteLine(checker.Validate("awdxtyhb"));
        }

        public class TextChecker
        {
            public string Validate(string text)
            {
                var checking = new (Func<string, bool> check, string message)[]
                {
                (IsEmpty, "Empty"),
                (IsTooShort, "Too short"),
                (IsTooLong, "Too long"),
                (HasDigits, "Has digits"),
                (HasPunctuation, "Has punctuation")
                };

                return checking
                    .Where(rule => rule.check(text))
                    .Select(rule => rule.message)
                    .DefaultIfEmpty("OK")
                    .First();
            }

            private bool IsEmpty(string text)
            {
                return string.IsNullOrWhiteSpace(text);
            }

            private bool IsTooShort(string text)
            {
                return text.Length < 5;
            }

            private bool IsTooLong(string text)
            {
                return text.Length > 100;
            }

            private bool HasDigits(string text)
            {
                return text.Any(char.IsDigit);
            }

            private bool HasPunctuation(string text)
            {
                return text.Any(char.IsPunctuation);
            }
        }
    }
}
