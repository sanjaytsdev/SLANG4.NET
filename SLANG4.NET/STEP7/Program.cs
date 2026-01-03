using Sprache;

namespace STEP7
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "program.txt";

            bool compile = args.Contains("--compile");

            try
            {
                string source = File.ReadAllText(path);
                var ast = Parser.ParseProgram(source);
                Console.WriteLine(compile);
                if (compile)
                {
                    var gen = new CodeGenerator("MyLang");
                    COMPILATIONCONTEXT.Compile(gen, ast);
                    gen.Complete();

                    var packer = new Lokad.ILPack.AssemblyGenerator();
                    packer.GenerateAssembly(gen.AssemblyBuilder, "MyLang.dll");

                    Console.WriteLine("Compiled → MyLang.dll");
                }
                else
                {
                    Evaluator.ExecuteProgram(ast);
                }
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