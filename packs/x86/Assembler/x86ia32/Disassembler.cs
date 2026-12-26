namespace Processors
{
    public static unsafe partial class x86ia32
    {
        private static int Read(byte* code, int available, ref int at, int bytes, out uint value)
        {
            value = 0;
            if (at + bytes > MaximumLength) return INVALID;
            if (at + bytes > available) return Truncated;
            for (int n = 0; n < bytes; n++) value |= (uint)code[at++] << (n * 8);
            return 0;
        }

        public static int Fetch(byte* code, int available, bool operand32, bool address32, ref ICacheEntry entry)
        {
            entry = default;
            entry.Index = InvalidIndex;
            int at = 0, result;
            uint v;
            bool opOverride = false, addrOverride = false;
            while (true)
            {
                result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                switch (v)
                {
                    case 0x66: opOverride = true; continue;
                    case 0x67: addrOverride = true; continue;
                    case 0x26: case 0x2E: case 0x36: case 0x3E: case 0x64: case 0x65: entry.Segment = (byte)v; continue;
                    case 0xF0: entry.Lock = 1; continue;
                    case 0xF2: case 0xF3: entry.Repeat = (byte)v; continue;
                }
                break;
            }
            entry.OperandSize = (byte)((operand32 ^ opOverride) ? 32 : 16);
            entry.AddressSize = (byte)((address32 ^ addrOverride) ? 32 : 16);
            if (v == 0x0F)
            {
                entry.Extended = 1;
                result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
            }
            entry.Opcode = (byte)v;
            uint encoding = entry.Extended != 0 ? ExtendedOpcodeTable[v] : OpcodeTable[v];
            if (entry.Extended == 0 && v is >= 0xD8 and <= 0xDF)
            {
                uint opcode = v;
                result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                entry.ModRM = (byte)v; entry.HasModRM = 1; entry.Reg = (byte)((v >> 3) & 7); entry.Rm = (byte)(v & 7); entry.Mod = (byte)(v >> 6);
                encoding = X87Forms[(opcode - 0xD8) * 256 + v];
            }
            else if (entry.Extended != 0 && encoding == InvalidEncoding && !opOverride && entry.Repeat != 0xF2)
            {
                uint vector = VectorForms[(entry.Repeat == 0xF3 ? 256u : 0u) + v];
                if (vector != InvalidEncoding)
                {
                    if ((vector & 0x80000000) != 0)
                    {
                        result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                        entry.ModRM = (byte)v; entry.HasModRM = 1; entry.Reg = (byte)((v >> 3) & 7); entry.Rm = (byte)(v & 7); entry.Mod = (byte)(v >> 6);
                        vector = VectorGroups[(vector & 0x7FFFFFFF) + entry.Reg];
                    }
                    encoding = vector;
                    if (entry.Repeat == 0xF3) { entry.MandatoryPrefix = 0xF3; entry.Repeat = 0; }
                }
            }
            if (encoding == InvalidEncoding) return Unsupported;
            if ((encoding & 0x80000000) != 0)
            {
                result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                entry.ModRM = (byte)v; entry.HasModRM = 1;
                entry.Reg = (byte)((v >> 3) & 7);
                entry.Rm = (byte)(v & 7);
                entry.Mod = (byte)(v >> 6);
                encoding = GroupForms[(encoding & 0x7FFFFFFF) + entry.Reg];
                if (encoding == InvalidEncoding) return INVALID;
                if (encoding == UnsupportedEncoding) return Unsupported;
            }
            entry.Index = (ushort)(encoding >> 8);
            entry.Encoding = (byte)encoding;
            ref readonly AssemblyForm form = ref Instructions[entry.Index].Syntaxes[entry.Encoding];
            entry.Form = form.Form;
            if (form.NativeKind != 0 && (entry.Lock != 0 && entry.Index != OpIndexes.ASM_CMPXCHG8B || entry.Repeat != 0)) return INVALID;
            entry.Width = (byte)((entry.Form & B) != 0 ? 8 : entry.OperandSize);
            if (entry.Index == OpIndexes.ASM_ARPL) entry.Width = 16;
            if ((entry.Form & M) != 0 && entry.HasModRM == 0)
            {
                result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                entry.ModRM = (byte)v; entry.HasModRM = 1;
                entry.Reg = (byte)((v >> 3) & 7);
                entry.Rm = (byte)(v & 7);
                entry.Mod = (byte)(v >> 6);
            }
            if ((form.ModConstraint == 1 && entry.Mod == 3) ||
                (form.ModConstraint == 2 && entry.Mod != 3)) return INVALID;
            if (entry.Index == OpIndexes.ASM_SFENCE && entry.ModRM != 0xF8) return INVALID;
            if (form.SegmentRegister != 255) entry.Reg = form.SegmentRegister;
            entry.Length = (byte)at;
            return entry.Index;
        }

        public static int FetchRegs(byte* code, int available, int index, ref ICacheEntry entry)
        {
            if ((uint)index >= InstructionCount || entry.Index != index || entry.Length == 0) return INVALID;
            int at = entry.Length, result;
            uint v;
            if (entry.HasModRM != 0)
            {
                if (entry.Mod != 3)
                {
                    entry.Memory = 1;
                    int disp = entry.Mod == 1 ? 1 : entry.Mod == 2 ? entry.AddressSize / 8 : 0;
                    if (entry.AddressSize == 32)
                    {
                        if (entry.Rm == 4)
                        {
                            result = Read(code, available, ref at, 1, out v); if (result < 0) return result;
                            entry.SIB = (byte)v; entry.HasSIB = 1;
                            entry.SIBBase = (byte)(v & 7);
                            entry.SIBIndex = (byte)((v >> 3) & 7);
                            entry.SIBScale = (byte)(v >> 6);
                            if (entry.Mod == 0 && entry.SIBBase == 5) disp = 4;
                        }
                        else if (entry.Mod == 0 && entry.Rm == 5) disp = 4;
                    }
                    else if (entry.Mod == 0 && entry.Rm == 6) disp = 2;
                    entry.DisplacementSize = (byte)disp;
                    result = Read(code, available, ref at, disp, out v); if (result < 0) return result;
                    entry.Displacement = disp == 1 ? (sbyte)v : disp == 2 ? (short)v : (int)v;
                }
            }
            ref readonly AssemblyForm form = ref Instructions[entry.Index].Syntaxes[entry.Encoding];
            int immediate = form.ImmediateSize == 255 ? entry.OperandSize / 8 : form.ImmediateSize;
            if (form.AbsoluteAddress != 0)
            {
                entry.Memory = 1;
                entry.DisplacementSize = (byte)(entry.AddressSize / 8);
                result = Read(code, available, ref at, entry.DisplacementSize, out v); if (result < 0) return result;
                entry.Displacement = (int)v;
            }
            if (entry.Memory != 0) entry.WritesMemory = form.WritesMemory;
            entry.ImmediateSize = (byte)immediate;
            result = Read(code, available, ref at, immediate, out v); if (result < 0) return result;
            entry.Immediate = v;
            if (form.SelectorSize != 0)
            {
                result = Read(code, available, ref at, form.SelectorSize, out v); if (result < 0) return result;
                entry.Selector = (ushort)v;
            }
            entry.Length = (byte)at;
            return at;
        }

        public static int Decode(byte* code, int available, bool operand32, bool address32, ref ICacheEntry entry)
        {
            int index = Fetch(code, available, operand32, address32, ref entry);
            if (index < 0) return index;
            return FetchRegs(code, available, index, ref entry);
        }

        public static uint BranchTarget(uint pc, in ICacheEntry op)
        {
            int displacement = op.ImmediateSize == 1 ? (sbyte)op.Immediate : op.ImmediateSize == 2 ? (short)op.Immediate : (int)op.Immediate;
            uint target = unchecked(pc + op.Length + (uint)displacement);
            return op.ImmediateSize == 2 ? target & 0xFFFFu : target;
        }

        private static readonly string[] Conditions = ["O", "NO", "B", "AE", "E", "NE", "BE", "A", "S", "NS", "P", "NP", "L", "GE", "LE", "G"];
        private static readonly string[] SegmentNames = ["ES", "CS", "SS", "DS", "FS", "GS"];
        private static readonly string[] Address16 = ["BX+SI", "BX+DI", "BP+SI", "BP+DI", "SI", "DI", "BP", "BX"];
        private static string Hex(uint value, int bytes) => "$" + value.ToString("X" + (bytes * 2));
        private static string Disp(int value) => value < 0 ? "-" + Hex(unchecked((uint)-value), 1) : "+" + Hex((uint)value, 1);
        // The memory a string instruction reads is in DS unless a prefix says otherwise.
        private static string SourceSegment(in ICacheEntry op) => op.Segment switch { 0x26 => "ES: ", 0x2E => "CS: ", 0x36 => "SS: ", 0x3E => "DS: ", 0x64 => "FS: ", 0x65 => "GS: ", _ => "" };
        private static string Operand(in ICacheEntry op, int width, bool lea = false)
        {
            if (op.Memory == 0) return GetRegStr(op.Rm, width);
            string address;
            if (op.HasModRM == 0) address = Hex(unchecked((uint)op.Displacement), op.AddressSize / 8);
            else if (op.AddressSize == 16)
                address = op.Mod == 0 && op.Rm == 6 ? Hex((uint)op.Displacement & 0xFFFF, 2) : Address16[op.Rm] + (op.Displacement == 0 ? "" : Disp(op.Displacement));
            else
            {
                int b = op.HasSIB != 0 ? op.SIBBase : op.Rm;
                int i = op.HasSIB != 0 ? op.SIBIndex : 4;
                bool noBase = op.Mod == 0 && b == 5;
                address = noBase ? "" : GetRegStr(b);
                if (i != 4) address += (address.Length == 0 ? "" : "+") + GetRegStr(i) + (op.SIBScale == 0 ? "" : "*" + (1 << op.SIBScale));
                if (address.Length == 0) address = Hex(unchecked((uint)op.Displacement), 4);
                else if (op.Displacement != 0) address += Disp(op.Displacement);
            }
            string segment = op.Segment switch { 0x26 => "ES:", 0x2E => "CS:", 0x36 => "SS:", 0x3E => "DS:", 0x64 => "FS:", 0x65 => "GS:", _ => "" };
            return (lea ? "" : width == 8 ? "BYTE PTR " : width == 16 ? "WORD PTR " : "DWORD PTR ") + segment + "[" + address + "]";
        }
        public static string Disassemble(byte* code, int available, uint pc, bool operand32, bool address32, out int width)
        {
            ICacheEntry op = default;
            int result = Decode(code, available, operand32, address32, ref op);
            width = result > 0 ? result : 0;
            return result < 0 ? (result == Truncated ? "TRUNCATED" : result == INVALID ? "INVALID" : "UNIMPLEMENTED") : Disassemble(op, pc);
        }
        public static string Disassemble(in ICacheEntry op, uint pc)
        {
            if (op.Index >= Instructions.Length) return "INVALID";
            string name = Instructions[op.Index].Instruction;
            ref readonly AssemblyForm form = ref Instructions[op.Index].Syntaxes[op.Encoding];
            if (form.NativeKind is >= 1 and <= 4) return DisassembleFloatingPoint(op, form, name);
            if (op.Index == OpIndexes.ASM_ENTER) return name + " " + Hex(op.Immediate & 0xFFFF, 2) + ", " + Hex(op.Immediate >> 16, 1);
            if (op.Index == OpIndexes.ASM_BOUND) return name + " " + GetRegStr(op.Reg, op.Width) + ", " + Operand(op, op.Width, true);
            if (op.Index == OpIndexes.ASM_ARPL) return name + " " + Operand(op, 16) + ", " + GetRegStr(op.Reg, 16);
            if (op.Index == OpIndexes.ASM_CMPXCHG8B) return (op.Lock != 0 ? "LOCK " : "") + name + " QWORD PTR " + Operand(op, 32, true);
            if (op.Index is OpIndexes.ASM_UD2 or OpIndexes.ASM_CLTS) return name;
            string prefix = (op.Lock != 0 ? "LOCK " : "") + (op.Repeat == 0xF2 ? "REPNE " : op.Repeat == 0xF3 ? (op.Index is OpIndexes.ASM_CMPS or OpIndexes.ASM_SCAS ? "REPE " : "REP ") : "");
            byte c = op.Opcode;
            int w = op.Width;
            string reg = GetRegStr(op.Reg, w), rm = Operand(op, w), imm = Hex(op.Immediate, op.ImmediateSize);
            // These extend their byte to the operand size: with its sign, it is not taken for a 128 to 255.
            if (op.Extended == 0 && c is 0x6A or 0x6B or 0x83 && (sbyte)op.Immediate < 0) imm = "-" + Hex((uint)-(sbyte)op.Immediate, 1);
            if (op.Index is OpIndexes.ASM_CPUID or OpIndexes.ASM_RDTSC or OpIndexes.ASM_RDMSR or OpIndexes.ASM_WRMSR or OpIndexes.ASM_STD) return name;
            if (op.Index is OpIndexes.ASM_INS or OpIndexes.ASM_OUTS or OpIndexes.ASM_CMPS or OpIndexes.ASM_LODS or OpIndexes.ASM_MOVS or OpIndexes.ASM_SCAS or OpIndexes.ASM_STOS) return (op.Index is OpIndexes.ASM_INS or OpIndexes.ASM_SCAS or OpIndexes.ASM_STOS ? "" : SourceSegment(op)) + prefix + name + (w == 8 ? "B" : w == 16 ? "W" : "D");
            if (op.Index is OpIndexes.ASM_PUSHA or OpIndexes.ASM_POPA) return name + (op.OperandSize == 32 ? "D" : "");
            if (op.Index == OpIndexes.ASM_XLAT) return SourceSegment(op) + "XLATB";
            if (op.Index is OpIndexes.ASM_AAA or OpIndexes.ASM_AAS or OpIndexes.ASM_DAA or OpIndexes.ASM_DAS) return prefix + name;
            if (op.Index is OpIndexes.ASM_AAD or OpIndexes.ASM_AAM) return prefix + name + (op.Immediate == 10 ? "" : " " + imm);
            if (op.Index == OpIndexes.ASM_INT) return name + " " + imm;
            if (op.Index is OpIndexes.ASM_BT or OpIndexes.ASM_BTS or OpIndexes.ASM_BTR or OpIndexes.ASM_BTC)
                return prefix + name + " " + rm + ", " + (op.ImmediateSize == 0 ? reg : imm);
            if (op.Index == OpIndexes.ASM_LOOP) return (c == 0xE0 ? "LOOPNE" : c == 0xE1 ? "LOOPE" : c == 0xE2 ? "LOOP" : op.AddressSize == 16 ? "JCXZ" : "JECXZ") + " " + Hex(BranchTarget(pc, op), 4);
            if (op.Index is OpIndexes.ASM_JMPF or OpIndexes.ASM_CALLF) return (op.Index == OpIndexes.ASM_JMPF ? "JMP FAR " : "CALL FAR ") + (op.Memory != 0 ? Operand(op, w, true) : Hex(op.Selector, 2) + ":" + imm);
            if (op.Index == OpIndexes.ASM_RETF) return name + (op.ImmediateSize != 0 ? " " + imm : "");
            if (op.Index is OpIndexes.ASM_LDS or OpIndexes.ASM_LES or OpIndexes.ASM_LSS or OpIndexes.ASM_LFS or OpIndexes.ASM_LGS) return name + " " + reg + ", " + Operand(op, w, true);
            if (op.Index is OpIndexes.ASM_CLI or OpIndexes.ASM_CLD or OpIndexes.ASM_HLT or OpIndexes.ASM_WBINVD or OpIndexes.ASM_INVD) return name;
            if (op.Index == OpIndexes.ASM_MOVCR) return "MOV " + (c == 0x20 ? GetRegStr(op.Rm) + ", CR" + op.Reg : "CR" + op.Reg + ", " + GetRegStr(op.Rm));
            if (op.Index is OpIndexes.ASM_IN or OpIndexes.ASM_OUT)
            {
                string port = op.ImmediateSize == 0 ? "DX" : imm;
                return name + " " + (op.Index == OpIndexes.ASM_IN ? GetRegStr(0, w) + ", " + port : port + ", " + GetRegStr(0, w));
            }
            if (op.Index is OpIndexes.ASM_PUSHSEG or OpIndexes.ASM_POPSEG)
                return (op.Index == OpIndexes.ASM_PUSHSEG ? "PUSH " : "POP ") + SegmentNames[op.Reg];
            if (op.Index is OpIndexes.ASM_PUSHF or OpIndexes.ASM_POPF or OpIndexes.ASM_IRET) return name + (op.OperandSize == 32 ? "D" : "");
            if (op.Index is OpIndexes.ASM_LTR or OpIndexes.ASM_LLDT or OpIndexes.ASM_LMSW) return name + " " + Operand(op, 16);
            if (op.Index is OpIndexes.ASM_SLDT or OpIndexes.ASM_STR or OpIndexes.ASM_SMSW) return name + " " + Operand(op, op.Memory != 0 ? 16 : op.OperandSize);
            if (op.Index is OpIndexes.ASM_SGDT or OpIndexes.ASM_SIDT or OpIndexes.ASM_LGDT or OpIndexes.ASM_LIDT or OpIndexes.ASM_INVLPG) return name + " " + Operand(op, w, true);
            if (op.Index == OpIndexes.ASM_MOVDR) return "MOV " + (c == 0x21 ? GetRegStr(op.Rm) + ", DR" + op.Reg : "DR" + op.Reg + ", " + GetRegStr(op.Rm));
            if (op.Index == OpIndexes.ASM_MOVSEG)
            {
                if (op.Reg >= SegmentNames.Length) return "INVALID";
                return "MOV " + (c == 0x8E ? SegmentNames[op.Reg] + ", " + Operand(op, 16) : Operand(op, op.Memory != 0 ? 16 : op.OperandSize) + ", " + SegmentNames[op.Reg]);
            }
            if (op.Index == OpIndexes.ASM_JCC) return prefix + "J" + Conditions[c & 15] + " " + Hex(BranchTarget(pc, op), 4);
            if (op.Index == OpIndexes.ASM_CMOVCC) return prefix + "CMOV" + Conditions[c & 15] + " " + reg + ", " + rm;
            if (op.Index == OpIndexes.ASM_SETCC) return prefix + "SET" + Conditions[c & 15] + " " + rm;
            if (op.Index is OpIndexes.ASM_CALL or OpIndexes.ASM_JMP) return prefix + name + " " + (op.HasModRM != 0 ? rm : Hex(BranchTarget(pc, op), 4));
            if (op.Index is OpIndexes.ASM_MOVZX or OpIndexes.ASM_MOVSX) return prefix + name + " " + reg + ", " + Operand(op, (c & 1) == 0 ? 8 : 16);
            if (op.Index == OpIndexes.ASM_LEA) return prefix + name + " " + reg + ", " + Operand(op, w, true);
            if (op.Index == OpIndexes.ASM_POP && op.HasModRM != 0) return prefix + name + " " + rm;
            if (op.Index is OpIndexes.ASM_SHLD or OpIndexes.ASM_SHRD) return prefix + name + " " + rm + ", " + reg + ", " + (op.ImmediateSize == 0 ? "CL" : imm);
            if (op.Index is OpIndexes.ASM_CMPXCHG or OpIndexes.ASM_XADD) return prefix + name + " " + rm + ", " + reg;
            if (op.Extended != 0)
                return prefix + name + " " + (op.HasModRM != 0 ? reg + ", " + rm : GetRegStr(c & 7, w));
            if (c <= 0x3D)
            {
                if (op.HasModRM != 0) return prefix + name + " " + ((c & 2) == 0 ? rm + ", " + reg : reg + ", " + rm);
                return prefix + name + " " + GetRegStr(0, w) + ", " + imm;
            }
            if (c is >= 0x40 and <= 0x5F) return prefix + name + " " + GetRegStr(c & 7, w);
            if (c is 0x68 or 0x6A) return prefix + name + (op.OperandSize == 16 ? " WORD " : " ") + imm;
            if (c is 0x69 or 0x6B) return prefix + name + " " + reg + ", " + rm + ", " + imm;
            if ((c is >= 0x80 and <= 0x83) || (c is 0xC6 or 0xC7)) return prefix + name + " " + rm + ", " + imm;
            if (c is >= 0x84 and <= 0x8B) return prefix + name + " " + ((c & 2) == 0 || (c is 0x86 or 0x87) ? rm + ", " + reg : reg + ", " + rm);
            if (c is >= 0x91 and <= 0x97) return prefix + name + " " + GetRegStr(0, w) + ", " + GetRegStr(c & 7, w);
            if (c == 0x98) return prefix + (w == 16 ? "CBW" : "CWDE");
            if (c == 0x99) return prefix + (w == 16 ? "CWD" : "CDQ");
            if (c is >= 0xA0 and <= 0xA3) return prefix + name + " " + ((c & 2) == 0 ? GetRegStr(0, w) + ", " + rm : rm + ", " + GetRegStr(0, w));
            if (c is 0xA8 or 0xA9) return prefix + name + " " + GetRegStr(0, w) + ", " + imm;
            if (c is >= 0xB0 and <= 0xBF) return prefix + name + " " + GetRegStr(c & 7, w) + ", " + imm;
            if (c is 0xC0 or 0xC1 or 0xD0 or 0xD1 or 0xD2 or 0xD3) return prefix + name + " " + rm + ", " + (c < 0xD0 ? imm : c < 0xD2 ? "1" : "CL");
            if (c == 0xC2) return prefix + name + " " + imm;
            if (c is 0xF6 or 0xF7 or 0xFE or 0xFF) return prefix + name + " " + rm + (op.ImmediateSize == 0 ? "" : ", " + imm);
            return prefix + name;
        }
        private static string DisassembleFloatingPoint(in ICacheEntry op, in AssemblyForm form, string name)
        {
            string Reg(int index, int kind) => kind switch { 1 => "MM" + index, 2 => "XMM" + index, 3 => "ST(" + index + ")", _ => GetRegStr(index) };
            string mem = form.MemoryBytes switch { 2 => "WORD PTR ", 4 => "DWORD PTR ", 8 => "QWORD PTR ", 10 => "TBYTE PTR ", 16 => "XMMWORD PTR ", _ => "" };
            string rm = op.Memory != 0 ? mem + Operand(op, 32, true) : Reg(op.Rm, form.RmKind);
            if (form.NativeKind == 1)
            {
                if (op.Memory != 0) return name + " " + rm;
                if (op.Index == OpIndexes.ASM_FNSTSW && op.ModRM == 0xE0) return name + " AX";
                // D8 leaves the result in ST(0), DC in ST(i).
                if (op.Index is OpIndexes.ASM_FADD or OpIndexes.ASM_FMUL or OpIndexes.ASM_FSUB or OpIndexes.ASM_FSUBR or OpIndexes.ASM_FDIV or OpIndexes.ASM_FDIVR)
                    return name + (op.Opcode == 0xD8 ? " ST(0), " + rm : " " + rm + ", ST(0)");
                return form.u32Mask == 0xF8FF ? name + " " + rm : name;
            }
            if (op.HasModRM == 0 || op.Index == OpIndexes.ASM_SFENCE) return name;
            if (op.Index == OpIndexes.ASM_MOVPS) name = "MOVUPS";
            if (op.Index == OpIndexes.ASM_MOVLPS && op.Mod == 3) name = "MOVHLPS";
            if (op.Index == OpIndexes.ASM_MOVHPS && op.Mod == 3) name = "MOVLHPS";
            string operands = form.RegKind == 4 ? rm : form.WritesMemory != 0 ? rm + ", " + Reg(op.Reg, form.RegKind) : Reg(op.Reg, form.RegKind) + ", " + rm;
            return name + " " + operands + (op.ImmediateSize != 0 ? ", " + Hex(op.Immediate, 1) : "");
        }
    }
}
