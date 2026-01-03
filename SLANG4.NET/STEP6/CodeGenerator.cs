using System.Reflection;
using System.Reflection.Emit;

namespace STEP6
{
    public sealed class CodeGenerator
    {
        private readonly ILGenerator _il;

        public CodeGenerator(string assemblyName)
        {
            var name = new AssemblyName(assemblyName);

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

        public void Complete()
        {
            _il.Emit(OpCodes.Ret);
            var programType = TypeBuilder.CreateType(); 
            var realMain = programType.GetMethod("Main", BindingFlags.Public | BindingFlags.Static);
            realMain.Invoke(null, null);
        }
    }

}