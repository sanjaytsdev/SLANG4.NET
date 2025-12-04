using Sprache;

namespace STEP4
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = args.Length > 0 ? args[0] : "program.txt";

            try
            {
                string source = File.ReadAllText(path);

                var ast = Parser.ParseProgram(source);
                Evaluator.ExecuteProgram(ast);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex switch
                {
                    ParseException p => $"Syntax error: {p.Message}",
                    SemanticException s => $"{s.Message}",
                    _ => $"Unexpected error: {ex.Message}"
                });
            }
        }
    }
}