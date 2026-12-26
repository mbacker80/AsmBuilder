namespace Processors
{
    public static unsafe partial class x86ia32
    {
        // Structured assembler for the decoded forms. Canonicalizes redundant
        // prefixes. This is not yet a general assembly-language text parser.
        public static int Assemble(in ICacheEntry op, bool operand32, bool address32, Span<byte> output)
        {
            if (op.Index >= Instructions.Length || op.Encoding >= Instructions[op.Index].Syntaxes.Length || op.OperandSize is not (16 or 32) || op.AddressSize is not (16 or 32)) return INVALID;
            ref readonly AssemblyForm form = ref Instructions[op.Index].Syntaxes[op.Encoding];
            Span<byte> bytes = stackalloc byte[MaximumLength];
            int at = 0;
            if (op.Lock != 0) bytes[at++] = 0xF0;
            if (op.Repeat != 0) bytes[at++] = op.Repeat;
            if (op.MandatoryPrefix != 0) bytes[at++] = op.MandatoryPrefix;
            if (op.Segment != 0) bytes[at++] = op.Segment;
            if ((op.OperandSize == 32) != operand32) bytes[at++] = 0x66;
            if ((op.AddressSize == 32) != address32) bytes[at++] = 0x67;
            // Emit the declared fixed bits and the decoded variable operand bits.
            int opcodeAt = op.Extended;
            if (form.FixedLength != opcodeAt + 1 + op.HasModRM) return INVALID;
            if (at + form.FixedLength + op.HasSIB > MaximumLength) return INVALID;
            for (int i = 0; i < form.FixedLength; i++)
            {
                byte operand = i < opcodeAt ? (byte)0x0F : i == opcodeAt ? op.Opcode : op.ModRM;
                byte value = (byte)(form.u32Value >> (i * 8)), mask = (byte)(form.u32Mask >> (i * 8));
                if ((operand & mask) != value) return INVALID;
                bytes[at++] = (byte)(value | (operand & ~mask));
            }
            if (op.HasSIB != 0) bytes[at++] = op.SIB;
            if (op.DisplacementSize is not (0 or 1 or 2 or 4) || op.ImmediateSize is not (0 or 1 or 2 or 3 or 4) || at + op.DisplacementSize + op.ImmediateSize > MaximumLength) return INVALID;
            for (int i = 0; i < op.DisplacementSize; i++) bytes[at++] = (byte)(op.Displacement >> (i * 8));
            for (int i = 0; i < op.ImmediateSize; i++) bytes[at++] = (byte)(op.Immediate >> (i * 8));
            if (form.SelectorSize != 0)
            {
                if (at + 2 > MaximumLength) return INVALID;
                bytes[at++] = (byte)op.Selector; bytes[at++] = (byte)(op.Selector >> 8);
            }
            ICacheEntry decoded = default;
            fixed (byte* source = bytes)
                if (Decode(source, at, operand32, address32, ref decoded) != at || decoded.Index != op.Index || decoded.Encoding != op.Encoding) return INVALID;
            if (output.Length < at) return Truncated;
            bytes[..at].CopyTo(output);
            return at;
        }
    }
}
