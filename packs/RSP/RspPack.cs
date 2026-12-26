namespace Processors
{
    public static unsafe partial class RSP
    {
        internal static IEnumerable<string> Templates => TextForms.Select(f => f.Syntax);
    }
}

namespace AsmBuilder.Packs
{
    public sealed class RspPack : MipsTextPack
    {
        public override string Name => "rsp";
        public override string[] Aliases => [];
        public override string Description => "Nintendo 64 signal processor, with its vector unit";
        public override bool BigEndian => true;
        public override ushort ElfMachine => 0;
        protected override bool HasFloat => false;
        protected override IEnumerable<string> Templates => Processors.RSP.Templates;
        protected override uint Assemble(string text) => Processors.RSP.Assemble(text);
        protected override string Print(uint word) => Bare(Processors.RSP.Disassemble(word));
    }
}
