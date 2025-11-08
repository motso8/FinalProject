using System;
using System.Globalization;
using System.Text.RegularExpressions;

class Calculator
{
    public static double Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new ArgumentException("Empty expression.");

        expression = expression.Replace(" ", "");
        expression = ReplaceFunctions(expression);
        return EvaluateMath(expression);
    }

    private static string ReplaceFunctions(string expr)
    {
        string pattern = "([a-zA-Z]+)\\(([^()]*)\\)";
        while (Regex.IsMatch(expr, pattern))
        {
            expr = Regex.Replace(expr, pattern, new MatchEvaluator(delegate (Match match)
            {
                string func = match.Groups[1].Value.ToLower();
                string arg = match.Groups[2].Value;
                double val = EvaluateMath(arg);
                double res = 0;

                switch (func)
                {
                    case "sqrt": res = Math.Sqrt(val); break;
                    case "sin": res = Math.Sin(ToRadians(val)); break;
                    case "cos": res = Math.Cos(ToRadians(val)); break;
                    case "tan": res = Math.Tan(ToRadians(val)); break;
                    case "log": res = Math.Log10(val); break;
                    case "ln": res = Math.Log(val); break;
                    case "abs": res = Math.Abs(val); break;
                    case "exp": res = Math.Exp(val); break;
                    default: throw new Exception("Unknown function: " + func);
                }

                return res.ToString(CultureInfo.InvariantCulture);
            }));
        }
        return expr;
    }

    private static double EvaluateMath(string expr)
    {
        while (expr.Contains("(") && expr.Contains(")"))
        {
            int close = expr.IndexOf(")");
            int open = expr.LastIndexOf("(", close);
            if (open == -1) break;

            string inner = expr.Substring(open + 1, close - open - 1);
            double innerVal = EvaluateMath(inner);

            expr = expr.Substring(0, open)
                + innerVal.ToString(CultureInfo.InvariantCulture)
                + expr.Substring(close + 1);
        }

        string[] operators = { "^", "*", "/", "%", "+", "-" };
        foreach (string op in operators)
        {
            expr = ApplyOperator(expr, op);
        }

        double result;
        if (double.TryParse(expr, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            return result;

        throw new Exception("Invalid format: " + expr);
    }

    private static string ApplyOperator(string expr, string op)
    {
        string pattern = "";
        switch (op)
        {
            case "^": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)\\^(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            case "*": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)\\*(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            case "/": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)/(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            case "%": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)%(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            case "+": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)\\+(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            case "-": pattern = "(-?[0-9]+(?:\\.[0-9]+)?)-(-?[0-9]+(?:\\.[0-9]+)?)"; break;
            default: throw new Exception("Unknown operator");
        }

 
        while (true)
        {
            Match match = Regex.Match(expr, pattern);
            if (!match.Success) break;

            double left = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            double right = double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            double val = 0;

            switch (op)
            {
                case "^": val = Math.Pow(left, right); break;
                case "*": val = left * right; break;
                case "/":
                    if (right == 0) throw new DivideByZeroException();
                    val = left / right; break;
                case "%": val = left % right; break;
                case "+": val = left + right; break;
                case "-": val = left - right; break;
            }

            string replacement = val.ToString(CultureInfo.InvariantCulture);

           
            expr = expr.Substring(0, match.Index) + replacement + expr.Substring(match.Index + match.Length);
        }

        return expr;
    }


    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Calculator");
        Console.WriteLine("Enter a math expression or 'exit' to quit.");
        Console.WriteLine("Examples:");
        Console.WriteLine("   2 + 3 * sqrt(9)");
        Console.WriteLine("   sin(30) + cos(60)");
        Console.WriteLine("   log(100) + 2^3");

        while (true)
        {
            Console.Write("\nInput: ");
            string input = Console.ReadLine();
            if (input == null) continue;
            if (input.Trim().ToLower() == "exit") break;

            try
            {
                double result = Calculator.Evaluate(input);
                Console.WriteLine("Result: " + result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
