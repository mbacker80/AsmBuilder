using System;
using System.Globalization;
namespace Processors
{
    // Symbolic operands for Assemble: registers, numbers and a parallel move after a colon.
    //   LRI AR0, 0x1000          MRR AX0L, AC1L          JMP LNZ, 0x8010      BLOOPI 30, 0x8020
    //   LRRI AX1H, @AR0          SI 0xFFFC, 0x8071       ANDCF AC0, 0x8000    LSR AC0, 8
    //   MULXMV AX0L, AX1H, AC1 : S AC1L, @AR3            NX : LS AX1H, AC1M
    // A form lists its operands in order. Each operand is a register set and the opcode bit its number
    // starts at, or one of: #n (n-bit number), ~ (negated 6-bit shift), & (second word),
    // ? (condition, always when left out), % (status bit).
    public static unsafe partial class DSP16
    {
        private static readonly string[] RegisterNames =
        [
            "AR0", "AR1", "AR2", "AR3", "IX0", "IX1", "IX2", "IX3", "WR0", "WR1", "WR2", "WR3", "ST0", "ST1", "ST2", "ST3",
            "AC0H", "AC1H", "CR", "SR", "PRODL", "PRODM", "PRODH", "PRODM2",
            "AX0L", "AX1L", "AX0H", "AX1H", "AC0L", "AC1L", "AC0M", "AC1M",
        ];
        private static readonly string[] ConditionNames =
            ["GE", "L", "G", "LE", "NZ", "Z", "NC", "C", "NCS", "CS", "NE32", "E32", "LNZ", "LZ", "O", ""];

        private static string OperandForm(string name) => name switch
        {
            "MRR" => "r5 r0",
            "LRI" or "LR" or "BLOOP" => "r0 &",
            "SR" => "& r0",
            "LRIS" or "LRS" => "x8 #8",
            "SRS" => "#8 c8",
            "SRSH" => "#8 h8",
            "SI" => "#8 &",
            "LRR" or "LRRD" or "LRRI" or "LRRN" => "r0 @5",
            "SRR" or "SRRD" or "SRRI" or "SRRN" => "@5 r0",
            "ILRR" or "ILRRD" or "ILRRI" or "ILRRN" => "m8 @0",
            "IAR" or "DAR" or "SUBARN" => "p0",
            "ADDARN" => "p0 i2",
            "JR" or "CALLR" => "? q5",
            "JMP" or "CALL" => "? &",
            "IF" or "RET" or "RTI" => "?",
            "LOOP" => "r0",
            "LOOPI" => "#8",
            "BLOOPI" => "#8 &",
            "SBSET" or "SBCLR" => "%",
            "ADDI" or "CMPI" or "ANDI" or "ORI" or "XORI" or "ANDF" or "ANDCF" => "a8 &",
            "ADDIS" or "CMPIS" => "a8 #8",
            "INC" or "INCM" or "DEC" or "DECM" or "NEG" or "CLRL" or "LSL16" or "LSR16" or "ADDP" or "SUBP" or "MOVP" or
                "MOVNP" or "MOVPZ" or "ADD" or "SUB" or "MOV" or "ANDC" or "ORC" or "XORC" or "NOT" or "LSRNR" or "ASRNR" => "a8",
            "ADDAX" or "ADDAXL" or "SUBAX" or "MOVAX" or "ANDR" or "ORR" or "XORR" or "ADDPAXZ" or "LSRNRX" or "ASRNRX" => "a8 X9",
            "ADDR" or "SUBR" or "MOVR" => "a8 w9",
            "CLR" or "ABS" or "TST" or "ASR16" => "a11",
            "CMPAXH" => "a11 y12",
            "TSTAXH" => "y8",
            "LSL" or "ASL" => "a8 #6",
            "LSR" or "ASR" => "a8 ~",
            "MUL" => "X11",
            "MULAC" or "MULMV" or "MULMVZ" => "X11 a8",
            "MULC" => "m12 y11",
            "MULCAC" or "MULCMV" or "MULCMVZ" => "m12 y11 a8",
            "MULX" => "e12 o11",
            "MULXAC" or "MULXMV" or "MULXMVZ" => "e12 o11 a8",
            "MADD" or "MSUB" => "X8",
            "MADDC" or "MSUBC" => "m9 y8",
            "MADDX" or "MSUBX" => "e9 o8",
            _ => "",
        };

        private static (int Base, string Form) ParallelForm(string name) => name switch
        {
            "DR" => (0x04, "p0"),
            "IR" => (0x08, "p0"),
            "NR" => (0x0C, "p0"),
            "MV" => (0x10, "w2 c0"),
            "S" => (0x20, "c3 @0"),
            "SN" => (0x24, "c3 @0"),
            "L" => (0x40, "x3 @0"),
            "LN" => (0x44, "x3 @0"),
            "LS" => (0x80, "w4 m0"),
            "SL" => (0x82, "w4 m0"),
            "LSN" => (0x84, "w4 m0"),
            "SLN" => (0x86, "w4 m0"),
            "LSM" => (0x88, "w4 m0"),
            "SLM" => (0x8A, "w4 m0"),
            "LSNM" => (0x8C, "w4 m0"),
            "SLNM" => (0x8E, "w4 m0"),
            "LD" => (0xC0, "e5 o4 @0"),
            "LDN" => (0xC4, "e5 o4 @0"),
            "LDM" => (0xC8, "e5 o4 @0"),
            "LDNM" => (0xCC, "e5 o4 @0"),
            "LDAX" => (0xC3, "X4 b5"),
            "LDAXN" => (0xC7, "X4 b5"),
            "LDAXM" => (0xCB, "X4 b5"),
            "LDAXNM" => (0xCF, "X4 b5"),
            _ => (-1, ""),
        };

        // First register, distance between registers and how many the field selects from.
        private static (int First, int Step, int Count) RegisterSet(char set) => set switch
        {
            'r' => (0, 1, 32),
            'p' or '@' => (0, 1, 4),
            'b' => (0, 1, 2),
            'q' => (0, 1, 8),
            'i' => (4, 1, 4),
            'h' => (16, 1, 2),
            'x' => (24, 1, 8),
            'w' => (24, 1, 4),
            'e' => (24, 2, 2),
            'o' => (25, 2, 2),
            'y' => (26, 1, 2),
            'c' => (28, 1, 4),
            _ => (30, 1, 2), // m
        };

        private static uint AssembleOperands(int index, string operands)
        {
            string parallel = string.Empty;
            int colon = operands.IndexOf(':');
            if (colon >= 0)
            {
                parallel = operands[(colon + 1)..].Trim();
                operands = operands[..colon].Trim();
            }
            int form = Array.FindIndex(EncodingForms, entry => entry.Index == index);
            if (form < 0) return uint.MaxValue;
            uint word = EncodingForms[form].Value;
            uint second = 0;
            if (!Encode(OperandForm(Instructions[index].Instruction), operands, ref word, ref second)) return uint.MaxValue;
            if (parallel.Length > 0)
            {
                int space = parallel.IndexOf(' ');
                if (space < 0 || word < 0x3000) return uint.MaxValue;
                (int value, string fields) = ParallelForm(parallel[..space].ToUpperInvariant());
                uint move = (uint)value;
                if (value < 0 || !Encode(fields, parallel[(space + 1)..], ref move, ref second)) return uint.MaxValue;
                if ((word & 0xF000) == 0x3000 && move > 0x7F) return uint.MaxValue;
                word |= move;
            }
            return Fetch((ushort)word) == index ? word | second << 16 : uint.MaxValue;
        }

        private static bool Encode(string form, string operands, ref uint word, ref uint second)
        {
            string[] fields = form.Length == 0 ? [] : form.Split(' ');
            string[] values = operands.Length == 0 ? [] : operands.Split(',', StringSplitOptions.TrimEntries);
            int next = 0;
            foreach (string field in fields)
            {
                char kind = field[0];
                if (kind == '?')
                {
                    int condition = values.Length == fields.Length
                        ? Array.IndexOf(ConditionNames, values[next++].ToUpperInvariant()) : 15;
                    if (condition < 0) return false;
                    word |= (uint)condition;
                    continue;
                }
                if (next == values.Length) return false;
                string text = values[next++].ToUpperInvariant();
                if (kind is '#' or '~' or '&' or '%')
                {
                    if (!Number(text, out int number)) return false;
                    switch (kind)
                    {
                        case '&' when number is >= -0x8000 and <= 0xFFFF:
                            second = (ushort)number;
                            break;
                        case '#' when field == "#6" && number is >= 0 and < 64:
                            word |= (uint)number;
                            break;
                        // An 8-bit operand is a count, a signed value or a register address in page FF.
                        case '#' when field == "#8" && number is (>= -0x80 and <= 0xFF) or (>= 0xFF00 and <= 0xFFFF):
                            word |= (byte)number;
                            break;
                        case '~' when number is > 0 and < 64:
                            word |= (uint)(64 - number);
                            break;
                        case '%' when number is >= 6 and <= 13:
                            word |= (uint)(number - 6);
                            break;
                        default:
                            return false;
                    }
                    continue;
                }
                int bit = int.Parse(field.AsSpan(1), CultureInfo.InvariantCulture);
                if (kind is 'a' or 'X')
                {
                    // A whole accumulator or auxiliary register.
                    string prefix = kind == 'a' ? "AC" : "AX";
                    if (text != prefix + "0" && text != prefix + "1") return false;
                    word |= (uint)(text[2] - '0') << bit;
                    continue;
                }
                if (kind is '@' or 'b')
                {
                    if (text.Length == 0 || text[0] != '@') return false;
                    text = text[1..];
                }
                (int first, int step, int count) = RegisterSet(kind);
                int offset = Array.IndexOf(RegisterNames, text) - first;
                if (offset < 0 || offset % step != 0 || offset / step >= count) return false;
                word |= (uint)(offset / step) << bit;
            }
            return next == values.Length;
        }

        private static bool Number(string text, out int value)
        {
            bool negative = text.StartsWith('-');
            if (negative) text = text[1..];
            bool valid = text.StartsWith("0X", StringComparison.Ordinal)
                ? int.TryParse(text.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
                : int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
            if (negative) value = -value;
            return valid;
        }
    }
}
