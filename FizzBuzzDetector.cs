using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Akvelon_Task
{
    class FizzBuzzDetector
    {
        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input must be between 7 and 100 characters long.");
            }

            string pattern = "([A-Za-z0-9']+)";

            var tokens = Regex.Split(input, pattern);

            int wordIndex = 0;
            int total = 0, fizz = 0, buzz = 0, fizzbuzz = 0;

            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i];

                if (string.IsNullOrEmpty(t))
                {
                    continue;
                }

                if (Regex.IsMatch(t, @"^[A-Za-z0-9']+$"))
                {
                    string cleaned = Regex.Replace(t, "[^A-Za-z0-9]", "");

                    if (cleaned.Length == 0)
                    {
                        continue;
                    }

                    wordIndex++;

                    bool multipleOf3 = (wordIndex % 3 == 0);
                    bool multipleOf5 = (wordIndex % 5 == 0);

                    if (multipleOf3 && multipleOf5)
                    {
                        tokens[i] = "FizzBuzz";
                        fizzbuzz++; total++;
                    }
                    else if (multipleOf3)
                    {
                        tokens[i] = "Fizz";
                        fizz++; total++;
                    }
                    else if (multipleOf5)
                    {
                        tokens[i] = "Buzz";
                        buzz++; total++;
                    }
                }
            }

            string output = string.Concat(tokens);

            return new FizzBuzzResult
            {
                Output = output,
                Count = total,
                FizzCount = fizz,
                BuzzCount = buzz,
                FizzBuzzCount = fizzbuzz
            };
        }
    }
}

