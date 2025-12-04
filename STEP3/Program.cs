using Sprache;
using STEP3;

namespace STEP3
{
    class Program
    {
        static void Main()
        {
            string input = "print 10/5;";
            try
            {
                var ast = Parser.ParseProgram(input);
                Evaluator.ExecuteProgram(ast);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex switch
                {
                    ParseException p => $"Syntax error: {p.Message}",
                    SemanticException s => $"Expression error: {s.Message}",
                    _ => $"Unexpected error: {ex.Message}"
                });
            }

        }
    }
}