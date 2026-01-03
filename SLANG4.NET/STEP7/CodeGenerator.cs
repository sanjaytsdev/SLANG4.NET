using System.Reflection;
using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace STEP7
{
    public sealed class CodeGenerator
    {
        private readonly ILGenerator _il;
        private readonly Dictionary<string, MethodBuilder> _functions = new(StringComparer.Ordinal);

        public CodeGenerator(string assemblyName)
        {
            var name = new AssemblyName(assemblyName)
            {
                Version = new Version(1, 0, 0, 0)
            };

            var asm = AssemblyBuilder.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run);
            var mod = asm.DefineDynamicModule(name.Name);
            var type = mod.DefineType("Program", TypeAttributes.Public | TypeAttributes.Class);

            var main = type.DefineMethod(
                "Main",
                MethodAttributes.Public | MethodAttributes.Static,
                typeof(void),
                Type.EmptyTypes);

            _il = main.GetILGenerator();

            AssemblyBuilder = asm;
            TypeBuilder = type;
            MethodBuilder = main;
        }

        public AssemblyBuilder AssemblyBuilder { get; }
        public TypeBuilder TypeBuilder { get; }
        public MethodBuilder MethodBuilder { get; }
        public ILGenerator IL => _il;

        public Dictionary<string, MethodBuilder> Functions => _functions;

        public void Complete()
        {
            _il.Emit(OpCodes.Ret);
            TypeBuilder.CreateType();
        }

        public MethodBuilder DefineFunction(string name, VarType returnType, List<ParamDecl> parameters)
        {
            var clrReturn = COMPILATIONCONTEXT.MapType(returnType);
            var clrParams = parameters.Select(p => COMPILATIONCONTEXT.MapType(p.Type)).ToArray();

            var mb = TypeBuilder.DefineMethod(
                name,
                MethodAttributes.Public | MethodAttributes.Static,
                clrReturn,
                clrParams);

            _functions[name] = mb; 

            return mb;
        }
    }

}