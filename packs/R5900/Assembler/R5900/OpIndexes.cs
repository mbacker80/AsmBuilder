using System;
using System.Collections.Generic;
using System.Text;

namespace Processors
{
    public static partial class R5900
    {
        public static class OpIndexes
        {
            public const int ASM_ABS_S = 0; public const int ASM_ADD = 1; public const int ASM_ADD_S = 2; public const int ASM_ADDA_S = 3; public const int ASM_ADDI = 4; public const int ASM_ADDIU = 5;
            public const int ASM_ADDU = 6; public const int ASM_AND = 7; public const int ASM_ANDI = 8; public const int ASM_BC0F = 9; public const int ASM_BC0FL = 10;
            public const int ASM_BC0T = 11; public const int ASM_BC0TL = 12; public const int ASM_BC1F = 13; public const int ASM_BC1FL = 14; public const int ASM_BC1T = 15;
            public const int ASM_BC1TL = 16; public const int ASM_BEQ = 17; public const int ASM_BEQL = 18; public const int ASM_BGEZ = 19; public const int ASM_BGEZAL = 20;
            public const int ASM_BGEZALL = 21; public const int ASM_BGEZL = 22; public const int ASM_BGTZ = 23; public const int ASM_BGTZL = 24; public const int ASM_BLEZ = 25;
            public const int ASM_BLEZL = 26; public const int ASM_BLTZ = 27; public const int ASM_BLTZAL = 28; public const int ASM_BLTZALL = 29; public const int ASM_BLTZL = 30;
            public const int ASM_BNE = 31; public const int ASM_BNEL = 32; public const int ASM_BREAK = 33; public const int ASM_C_EQ_S = 34; public const int ASM_C_F_S = 35;
            public const int ASM_C_LE_S = 36; public const int ASM_C_LT_S = 37; public const int ASM_CACHE = 38; public const int ASM_CFC1 = 39; public const int ASM_CTC1 = 40;
            public const int ASM_CVT_S_W = 41; public const int ASM_CVT_W_S = 42; public const int ASM_DADD = 43; public const int ASM_DADDI = 44; public const int ASM_DADDIU = 45;
            public const int ASM_DADDU = 46; public const int ASM_DI = 47; public const int ASM_DIV = 48; public const int ASM_DIV_S = 49; public const int ASM_DIV1 = 50;
            public const int ASM_DIVU = 51; public const int ASM_DIVU1 = 52; public const int ASM_DSLL = 53; public const int ASM_DSLL32 = 54; public const int ASM_DSLLV = 55;
            public const int ASM_DSRA = 56; public const int ASM_DSRA32 = 57; public const int ASM_DSRAV = 58; public const int ASM_DSRL = 59; public const int ASM_DSRL32 = 60;
            public const int ASM_DSRLV = 61; public const int ASM_DSUB = 62; public const int ASM_DSUBU = 63; public const int ASM_EI = 64; public const int ASM_ERET = 65;
            public const int ASM_J = 66; public const int ASM_JAL = 67; public const int ASM_JALR = 68; public const int ASM_JR = 69; public const int ASM_LB = 70;
            public const int ASM_LBU = 71; public const int ASM_LD = 72; public const int ASM_LDL = 73; public const int ASM_LDR = 74; public const int ASM_LH = 75;
            public const int ASM_LHU = 76; public const int ASM_LQ = 77; public const int ASM_LUI = 78; public const int ASM_LW = 79; public const int ASM_LWC1 = 80;
            public const int ASM_LWL = 81; public const int ASM_LWR = 82; public const int ASM_LWU = 83; public const int ASM_MADD = 84; public const int ASM_MADD_S = 85;
            public const int ASM_MADD1 = 86; public const int ASM_MADDA_S = 87; public const int ASM_MADDU = 88; public const int ASM_MADDU1 = 89; public const int ASM_MAX_S = 90;
            public const int ASM_MFC0 = 91; public const int ASM_MFC1 = 92; public const int ASM_MFHI = 93; public const int ASM_MFHI1 = 94; public const int ASM_MFLO = 95;
            public const int ASM_MFLO1 = 96; public const int ASM_MFSA = 97; public const int ASM_MIN_S = 98; public const int ASM_MOV_S = 99; public const int ASM_MOVN = 100;
            public const int ASM_MOVZ = 101; public const int ASM_MSUB_S = 102; public const int ASM_MSUBA_S = 103; public const int ASM_MTC0 = 104; public const int ASM_MTC1 = 105;
            public const int ASM_MTHI = 106; public const int ASM_MTHI1 = 107; public const int ASM_MTLO = 108; public const int ASM_MTLO1 = 109; public const int ASM_MTSA = 110;
            public const int ASM_MTSAB = 111; public const int ASM_MTSAH = 112; public const int ASM_MUL_S = 113; public const int ASM_MULA_S = 114; public const int ASM_MULT = 115;
            public const int ASM_MULT1 = 116; public const int ASM_MULTU = 117; public const int ASM_MULTU1 = 118; public const int ASM_NEG_S = 119; public const int ASM_NOP = 120;
            public const int ASM_NOR = 121; public const int ASM_OR = 122; public const int ASM_ORI = 123; public const int ASM_PABSH = 124; public const int ASM_PABSW = 125;
            public const int ASM_PADDB = 126; public const int ASM_PADDH = 127; public const int ASM_PADDSB = 128; public const int ASM_PADDSH = 129; public const int ASM_PADDSW = 130;
            public const int ASM_PADDUB = 131; public const int ASM_PADDUH = 132; public const int ASM_PADDUW = 133; public const int ASM_PADDW = 134; public const int ASM_PADSBH = 135;
            public const int ASM_PAND = 136; public const int ASM_PCEQB = 137; public const int ASM_PCEQH = 138; public const int ASM_PCEQW = 139; public const int ASM_PCGTB = 140;
            public const int ASM_PCGTH = 141; public const int ASM_PCGTW = 142; public const int ASM_PCPYH = 143; public const int ASM_PCPYLD = 144; public const int ASM_PCPYUD = 145;
            public const int ASM_PDIVBW = 146; public const int ASM_PDIVUW = 147; public const int ASM_PDIVW = 148; public const int ASM_PEXCH = 149; public const int ASM_PEXCW = 150;
            public const int ASM_PEXEH = 151; public const int ASM_PEXEW = 152; public const int ASM_PEXT5 = 153; public const int ASM_PEXTLB = 154; public const int ASM_PEXTLH = 155;
            public const int ASM_PEXTLW = 156; public const int ASM_PEXTUB = 157; public const int ASM_PEXTUH = 158; public const int ASM_PEXTUW = 159; public const int ASM_PHMADH = 160;
            public const int ASM_PHMSBH = 161; public const int ASM_PINTEH = 162; public const int ASM_PINTH = 163; public const int ASM_PLZCW = 164; public const int ASM_PMADDH = 165;
            public const int ASM_PMADDUW = 166; public const int ASM_PMADDW = 167; public const int ASM_PMAXH = 168; public const int ASM_PMAXW = 169; public const int ASM_PMFHI = 170;
            public const int ASM_PMFHL_LH = 171; public const int ASM_PMFHL_LW = 172; public const int ASM_PMFHL_SH = 173; public const int ASM_PMFHL_SLW = 174; public const int ASM_PMFHL_UW = 175;
            public const int ASM_PMFLO = 176; public const int ASM_PMINH = 177; public const int ASM_PMINW = 178; public const int ASM_PMSUBH = 179; public const int ASM_PMSUBW = 180;
            public const int ASM_PMTHI = 181; public const int ASM_PMTHL_LW = 182; public const int ASM_PMTLO = 183; public const int ASM_PMULTH = 184; public const int ASM_PMULTUW = 185;
            public const int ASM_PMULTW = 186; public const int ASM_PNOR = 187; public const int ASM_POR = 188; public const int ASM_PPAC5 = 189; public const int ASM_PPACB = 190;
            public const int ASM_PPACH = 191; public const int ASM_PPACW = 192; public const int ASM_PREF = 193; public const int ASM_PREVH = 194; public const int ASM_PROT3W = 195;
            public const int ASM_PSLLH = 196; public const int ASM_PSLLVW = 197; public const int ASM_PSLLW = 198; public const int ASM_PSRAH = 199; public const int ASM_PSRAVW = 200;
            public const int ASM_PSRAW = 201; public const int ASM_PSRLH = 202; public const int ASM_PSRLVW = 203; public const int ASM_PSRLW = 204; public const int ASM_PSUBB = 205;
            public const int ASM_PSUBH = 206; public const int ASM_PSUBSB = 207; public const int ASM_PSUBSH = 208; public const int ASM_PSUBSW = 209; public const int ASM_PSUBUB = 210;
            public const int ASM_PSUBUH = 211; public const int ASM_PSUBUW = 212; public const int ASM_PSUBW = 213; public const int ASM_PXOR = 214; public const int ASM_QFSRV = 215;
            public const int ASM_RSQRT_S = 216; public const int ASM_SB = 217; public const int ASM_SD = 218; public const int ASM_SDL = 219; public const int ASM_SDR = 220;
            public const int ASM_SH = 221; public const int ASM_SLL = 222; public const int ASM_SLLV = 223; public const int ASM_SLT = 224; public const int ASM_SLTI = 225;
            public const int ASM_SLTIU = 226; public const int ASM_SLTU = 227; public const int ASM_SQ = 228; public const int ASM_SQRT_S = 229; public const int ASM_SRA = 230;
            public const int ASM_SRAV = 231; public const int ASM_SRL = 232; public const int ASM_SRLV = 233; public const int ASM_SUB = 234; public const int ASM_SUB_S = 235;
            public const int ASM_SUBA_S = 236; public const int ASM_SUBU = 237; public const int ASM_SW = 238; public const int ASM_SWC1 = 239; public const int ASM_SWL = 240;
            public const int ASM_SWR = 241; public const int ASM_SYNC = 242; public const int ASM_SYNC_P = 243; public const int ASM_SYSCALL = 244; public const int ASM_TEQ = 245;
            public const int ASM_TEQI = 246; public const int ASM_TGE = 247; public const int ASM_TGEI = 248; public const int ASM_TGEIU = 249; public const int ASM_TGEU = 250;
            public const int ASM_TLBP = 251; public const int ASM_TLBR = 252; public const int ASM_TLBWI = 253; public const int ASM_TLBWR = 254; public const int ASM_TLT = 255;
            public const int ASM_TLTI = 256; public const int ASM_TLTIU = 257; public const int ASM_TLTU = 258; public const int ASM_TNE = 259; public const int ASM_TNEI = 260;
            public const int ASM_XOR = 261; public const int ASM_XORI = 262; public static readonly string[] Instr = {
            "ABS.S", "ADD", "ADD.S", "ADDA.S", "ADDI", "ADDIU", "ADDU", "AND", "ANDI", "BC0F", "BC0FL", "BC0T", "BC0TL", "BC1F", "BC1FL", "BC1T", "BC1TL", "BEQ", "BEQL", "BGEZ", "BGEZAL",
            "BGEZALL", "BGEZL", "BGTZ", "BGTZL", "BLEZ", "BLEZL", "BLTZ", "BLTZAL", "BLTZALL", "BLTZL", "BNE", "BNEL", "BREAK", "C.EQ.S", "C.F.S", "C.LE.S", "C.LT.S", "CACHE", "CFC1", "CTC1",
            "CVT.S.W", "CVT.W.S", "DADD", "DADDI", "DADDIU", "DADDU", "DI", "DIV", "DIV.S", "DIV1", "DIVU", "DIVU1", "DSLL", "DSLL32", "DSLLV", "DSRA", "DSRA32", "DSRAV", "DSRL", "DSRL32",
            "DSRLV", "DSUB", "DSUBU", "EI", "ERET", "J", "JAL", "JALR", "JR", "LB", "LBU", "LD", "LDL", "LDR", "LH", "LHU", "LQ", "LUI", "LW", "LWC1",
            "LWL", "LWR", "LWU", "MADD", "MADD.S", "MADD1", "MADDA.S", "MADDU", "MADDU1", "MAX.S", "MFC0", "MFC1", "MFHI", "MFHI1", "MFLO", "MFLO1", "MFSA", "MIN.S", "MOV.S", "MOVN",
            "MOVZ", "MSUB.S", "MSUBA.S", "MTC0", "MTC1", "MTHI", "MTHI1", "MTLO", "MTLO1", "MTSA", "MTSAB", "MTSAH", "MUL.S", "MULA.S", "MULT", "MULT1", "MULTU", "MULTU1", "NEG.S", "NOP",
            "NOR", "OR", "ORI", "PABSH", "PABSW", "PADDB", "PADDH", "PADDSB", "PADDSH", "PADDSW", "PADDUB", "PADDUH", "PADDUW", "PADDW", "PADSBH", "PAND", "PCEQB", "PCEQH", "PCEQW", "PCGTB",
            "PCGTH", "PCGTW", "PCPYH", "PCPYLD", "PCPYUD", "PDIVBW", "PDIVUW", "PDIVW", "PEXCH", "PEXCW", "PEXEH", "PEXEW", "PEXT5", "PEXTLB", "PEXTLH", "PEXTLW", "PEXTUB", "PEXTUH", "PEXTUW", "PHMADH",
            "PHMSBH", "PINTEH", "PINTH", "PLZCW", "PMADDH", "PMADDUW", "PMADDW", "PMAXH", "PMAXW", "PMFHI", "PMFHL.LH", "PMFHL.LW", "PMFHL.SH", "PMFHL.SLW", "PMFHL.UW", "PMFLO", "PMINH", "PMINW", "PMSUBH", "PMSUBW",
            "PMTHI", "PMTHL.LW", "PMTLO", "PMULTH", "PMULTUW", "PMULTW", "PNOR", "POR", "PPAC5", "PPACB", "PPACH", "PPACW", "PREF", "PREVH", "PROT3W", "PSLLH", "PSLLVW", "PSLLW", "PSRAH", "PSRAVW",
            "PSRAW", "PSRLH", "PSRLVW", "PSRLW", "PSUBB", "PSUBH", "PSUBSB", "PSUBSH", "PSUBSW", "PSUBUB", "PSUBUH", "PSUBUW", "PSUBW", "PXOR", "QFSRV", "RSQRT.S", "SB", "SD", "SDL", "SDR",
            "SH", "SLL", "SLLV", "SLT", "SLTI", "SLTIU", "SLTU", "SQ", "SQRT.S", "SRA", "SRAV", "SRL", "SRLV", "SUB", "SUB.S", "SUBA.S", "SUBU", "SW", "SWC1", "SWL",
            "SWR", "SYNC", "SYNC.P", "SYSCALL", "TEQ", "TEQI", "TGE", "TGEI", "TGEIU", "TGEU", "TLBP", "TLBR", "TLBWI", "TLBWR", "TLT", "TLTI", "TLTIU", "TLTU", "TNE", "TNEI",
            "XOR", "XORI" };
        }
    }
}