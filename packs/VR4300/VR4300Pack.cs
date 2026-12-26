namespace Processors
{
    public static unsafe partial class VR4300
    {
        internal static IEnumerable<string> Templates => TextForms.Select(f => f.Syntax);
    }
}

namespace AsmBuilder.Packs
{
    public sealed class VR4300Pack : MipsTextPack
    {
        public override string Name => "vr4300";
        public override string[] Aliases => ["n64", "r4300"];
        public override string Description => "Nintendo 64";
        public override bool BigEndian => true;
        public override uint ElfFlags => 0x20000001;
        protected override string MoveOp => "daddu";
        protected override string Store => "sd";
        protected override string LoadOp => "ld";
        protected override int Slot => 8;
        protected override IEnumerable<string> Templates => Processors.VR4300.Templates;
        protected override uint Assemble(string text) => Processors.VR4300.Assemble(text);
        protected override string Print(uint word) => Bare(Processors.VR4300.Disassemble(word));
    }
}
