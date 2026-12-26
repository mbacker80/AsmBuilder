namespace Processors
{
    public static unsafe partial class DSP16
    {
        private static readonly string[] Moves = ["LDAX", "LDAXN", "LDAXM", "LDAXNM", "LD", "LDN", "LDM", "LDNM", "LS", "SL", "LSN", "SLN", "LSM", "SLM", "LSNM", "SLNM", "L", "LN", "S", "SN", "MV", "DR", "IR", "NR"];

        internal static IEnumerable<string> Texts(string name, ushort word, string second)
        {
            string text = $"{name} {Operands(OperandForm(name), word, second)}".TrimEnd();
            int move = word < 0x3000 ? 0 : word & (word >> 12 == 3 ? 0x7F : 0xFF);
            if (move == 0) return [text];
            return Moves.Where(m => ParallelForm(m).Base is var value && (move & value) == value).Select(m => $"{text} : {m} {Operands(ParallelForm(m).Form, move, second)}");
        }

        private static string Operands(string form, int word, string second)
        {
            var all = new List<string>();
            foreach (string field in form.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                char kind = field[0];
                if (kind == '?') { if ((word & 15) != 15) all.Add(ConditionNames[word & 15]); continue; }
                if (kind is '#' or '~' or '&' or '%')
                {
                    all.Add(kind switch { '&' => second, '~' => (64 - (word & 63)).ToString(), '%' => ((word & 7) + 6).ToString(), _ => field == "#6" ? (word & 63).ToString() : "$" + (word & 255).ToString("X2") });
                    continue;
                }
                int bits = word >> int.Parse(field.AsSpan(1));
                if (kind is 'a' or 'X') { all.Add((kind == 'a' ? "AC" : "AX") + (bits & 1)); continue; }
                (int first, int step, int count) = RegisterSet(kind);
                all.Add((kind is '@' or 'b' ? "@" : "") + RegisterNames[first + (bits & count - 1) * step]);
            }
            return string.Join(", ", all);
        }
    }
}

namespace AsmBuilder.Packs
{
    public sealed class Dsp16Pack : RamFramePack
    {
        public override string Name => "dsp16";
        public override string[] Aliases => ["gc-dsp"];
        public override string Description => "GameCube and Wii sound processor";
        public override bool BigEndian => true;
        public override int Alignment => 2;
        public override int WordBytes => 2;
        public override int Unit => 2;

        public override bool Knows(string mnemonic) => Processors.DSP16.InstrToIndex(mnemonic) >= 0 || mnemonic.StartsWith("if", StringComparison.OrdinalIgnoreCase);

        public override unsafe byte[] Encode(string text)
        {
            // IF is a word of the scripting language: here the condition is part of the name, IFLNZ.
            if (text.Length > 2 && text.StartsWith("if", StringComparison.OrdinalIgnoreCase) && text[2] != ' ') text = "IF " + text[2..];
            uint code = Processors.DSP16.Assemble(text);
            // The assembler reads the words that the disassembler prints with $, and operands with 0x.
            if (code == uint.MaxValue) code = Processors.DSP16.Assemble(text.Replace("$", "0x"));
            if (code == uint.MaxValue) return null;
            byte[] first = Bytes((ushort)code, 2, true);
            return Processors.DSP16.NativeWidthTable[(ushort)code] == 2 ? [.. first, .. Bytes(code >> 16, 2, true)] : first;
        }

        public override unsafe Decoded Decode(byte[] data, int offset, uint address)
        {
            if (offset + 2 > data.Length) return null;
            ushort first = (ushort)(data[offset] << 8 | data[offset + 1]);
            ushort second = offset + 4 <= data.Length ? (ushort)(data[offset + 2] << 8 | data[offset + 3]) : (ushort)0;
            string plain = Processors.DSP16.Disassemble(offset + 4 <= data.Length ? [first, second] : [first], 0);
            if (NoText(plain)) return null;
            var what = new Decoded { Length = Processors.DSP16.NativeWidthTable[first] * 2, Plain = plain.ToLowerInvariant() };
            string name = what.Plain.Split(' ')[0];
            bool always = (first & 15) == 15;
            if (name is "jmp" or "call" or "bloop" or "bloopi")
            {
                what.Target = second * 2u;
                what.Flow = name == "call" ? Flow.Call : name == "jmp" && always ? Flow.Jump : Flow.Branch;
            }
            what.Ends = name == "halt" || always && name is "jmp" or "jr" or "ret" or "rti";
            what.Text = Processors.DSP16.Texts(name.ToUpperInvariant(), first, what.Flow == Flow.None ? "$" + second.ToString("X4") : Decoded.Label)
                .Select(t => t.StartsWith("IF ") ? "IF" + t[3..] : t)
                .FirstOrDefault(t => Encode(t.Replace(Decoded.Label, "$" + second.ToString("X4"))) is { } bytes && bytes.AsSpan().SequenceEqual(data.AsSpan(offset, what.Length)))?.ToLowerInvariant() ?? what.Plain;
            return what;
        }

        public override string Number(Symbol s) => "$" + s.Within(0, 0xFFFF).ToString("X4");

        private const string Work = "AC1", Other = "AX1H";

        public override string Register(string name) => name.ToUpperInvariant() is "AR0" or "AR1" or "AR2" or "AR3" or "IX0" or "IX1" or "IX2" or "IX3"
            or "AX0L" or "AX0H" or "AX1L" or "AC0M" ? name.ToUpperInvariant() : null;
        public override int Bits(string register) => 16;
        protected override int DataWords => 0x1000;
        protected override string ReturnRegister(Operand value) => "AC0M";

        public override void Load(ICode c, string register, Operand value, bool wide = false)
        {
            if (!value.IsRegister) c.Emit($"LRI {register}, {(value.IsLabel ? value.Text : "$" + Fit(value.Value, 16).ToString("X4"))}");
            else if (register != value.Text) c.Emit($"MRR {register}, {value.Text}");
        }

        // A register that ADDR, SUBR and MOVR take.
        private string Operand2(ICode c, Operand value)
        {
            if (value.IsRegister && value.Text.StartsWith("AX")) return value.Text;
            Load(c, Other, value);
            return Other;
        }

        private void ToWork(ICode c, string register) => c.Emit($"MOVR {Work}, {Operand2(c, Operand.Register(register))}");

        public override void Math(ICode c, string register, string op, Operand value)
        {
            if (op is not ("+=" or "-=" or "<<" or ">>")) throw Operator(op);
            int by = op is "<<" or ">>" ? Shift(value, 16) : 0;
            if (value.IsNumber && value.Value == 0) return;
            ToWork(c, register);
            if (op == ">>")
            {
                // Down from the top of the 40 bits, for no sign to come along.
                c.Emit($"LSL {Work}, 8");
                c.Emit($"LSR {Work}, {24 + by}");
            }
            else
            {
                if (op == "<<") c.Emit($"LSL {Work}, {by}");
                else if (value.IsNumber) c.Emit($"ADDI {Work}, {(short)((short)Fit(value.Value, 16) * (op == "+=" ? 1 : -1))}");
                else c.Emit($"{(op == "+=" ? "ADDR" : "SUBR")} {Work}, {Operand2(c, value)}");
                c.Emit($"LSR16 {Work}");        // the middle part may saturate when it is read, the low part does not
            }
            c.Emit($"MRR {register}, AC1L");
        }

        public override void Branch(ICode c, string register, string op, Operand value, string label)
        {
            ToWork(c, register);
            if (value.IsNumber) c.Emit($"CMPI {Work}, {(short)Fit(value.Value, 16)}");
            else c.Emit($"SUBR {Work}, {Operand2(c, value)}");
            c.Emit($"JMP {op switch { "==" => "Z", "!=" => "NZ", "<" => "L", "<=" => "LE", ">" => "G", _ => "GE" }}, :{label}");
        }

        public override void Jump(ICode c, string label) => c.Emit("JMP :" + label);
        public override void CallLabel(ICode c, string label) => c.Emit("CALL :" + label);
        public override string Hook(string label, bool call) => (call ? "CALL :" : "JMP :") + label;

        public override void Enter(ICode c, Function function)
        {
            if (function.Bare) return;
            int at = Frame(c, function);
            foreach (string r in function.Saved) c.Emit($"SR ${at++:X4}, {r}");
        }

        public override void Leave(ICode c, Function function)
        {
            if (!function.Bare)
            {
                int at = Frame(c, function);
                foreach (string r in function.Saved) c.Emit($"LR {r}, ${at++:X4}");
            }
            c.Emit("RET");
        }
    }
}
