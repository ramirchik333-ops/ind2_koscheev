using System;
using System.Collections.Generic;
using System.Linq;

namespace ind2._1_var6_koscheev
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите инфиксное выражение: ");
            string infix = Console.ReadLine();
            Console.WriteLine($"префиксное: {InfixToPrefix(infix)}");
        }
        static string InfixToPrefix(string infix)
        {
            string reverstd = new string(infix.Reverse().Select(c => c == '(' ? ')' : c == ')' ? '(' : c).ToArray());
            return new string(InfixToPrefix(reverstd).Reverse().ToArray());
        }
        static string InfixToPostfix(string expr)
        {
            var stack = new Stack<char>();
            var result = new List<char>();
            foreach (char c in expr)
            {
                if (char.IsLetterOrDigit(c))
                    result.Add(c);
                else if (c == '(')
                    stack.Push(c);
                else if (c == ')')
                {
                    while (stack.Peek() != '(')
                        result.Add(stack.Pop());
                    stack.Pop();
                }
                else
                {
                    while (stack.Count > 0 && Precedence(stack.Peek()) >= Precedence(c))
                        result.Add(stack.Pop());
                    stack.Push(c);
                }
            }
            while (stack.Count > 0)
                result.Add(stack.Pop());
            return new string(result.ToArray());
        }
        static int Precedence(char op) => op switch
        {
            '^' => 3,
            '*' or '/' => 2,
            '+' or '-' => 1,
            _ => 0
        };
    }
}
