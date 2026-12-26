using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class VR4300
    {
        public static class OpIndexes
        {
            public const int ASM_ABS_D = 0; public const int ASM_ABS_S = 1; public const int ASM_ADD = 2; public const int ASM_ADD_D = 3; public const int ASM_ADD_S = 4;
            public const int ASM_ADDI = 5; public const int ASM_ADDIU = 6; public const int ASM_ADDU = 7; public const int ASM_AND = 8; public const int ASM_ANDI = 9;
            public const int ASM_BC1F = 10; public const int ASM_BC1FL = 11; public const int ASM_BC1T = 12; public const int ASM_BC1TL = 13; public const int ASM_BEQ = 14;
            public const int ASM_BEQL = 15; public const int ASM_BGEZ = 16; public const int ASM_BGEZAL = 17; public const int ASM_BGEZALL = 18; public const int ASM_BGEZL = 19;
            public const int ASM_BGTZ = 20; public const int ASM_BGTZL = 21; public const int ASM_BLEZ = 22; public const int ASM_BLEZL = 23; public const int ASM_BLTZ = 24;
            public const int ASM_BLTZAL = 25; public const int ASM_BLTZALL = 26; public const int ASM_BLTZL = 27; public const int ASM_BNE = 28; public const int ASM_BNEL = 29;
            public const int ASM_BREAK = 30; public const int ASM_C_EQ_D = 31; public const int ASM_C_EQ_S = 32; public const int ASM_C_F_D = 33; public const int ASM_C_F_S = 34;
            public const int ASM_C_LE_D = 35; public const int ASM_C_LE_S = 36; public const int ASM_C_LT_D = 37; public const int ASM_C_LT_S = 38; public const int ASM_C_NGE_D = 39;
            public const int ASM_C_NGE_S = 40; public const int ASM_C_NGL_D = 41; public const int ASM_C_NGL_S = 42; public const int ASM_C_NGLE_D = 43; public const int ASM_C_NGLE_S = 44;
            public const int ASM_C_NGT_D = 45; public const int ASM_C_NGT_S = 46; public const int ASM_C_OLE_D = 47; public const int ASM_C_OLE_S = 48; public const int ASM_C_OLT_D = 49;
            public const int ASM_C_OLT_S = 50; public const int ASM_C_SEQ_D = 51; public const int ASM_C_SEQ_S = 52; public const int ASM_C_SF_D = 53; public const int ASM_C_SF_S = 54;
            public const int ASM_C_UEQ_D = 55; public const int ASM_C_UEQ_S = 56; public const int ASM_C_ULE_D = 57; public const int ASM_C_ULE_S = 58; public const int ASM_C_ULT_D = 59;
            public const int ASM_C_ULT_S = 60; public const int ASM_C_UN_D = 61; public const int ASM_C_UN_S = 62; public const int ASM_CACHE = 63; public const int ASM_CEIL_L_D = 64;
            public const int ASM_CEIL_L_S = 65; public const int ASM_CEIL_W_D = 66; public const int ASM_CEIL_W_S = 67; public const int ASM_CFC1 = 68; public const int ASM_CTC1 = 69;
            public const int ASM_CVT_D_L = 70; public const int ASM_CVT_D_S = 71; public const int ASM_CVT_D_W = 72; public const int ASM_CVT_L_D = 73; public const int ASM_CVT_L_S = 74;
            public const int ASM_CVT_S_D = 75; public const int ASM_CVT_S_L = 76; public const int ASM_CVT_S_W = 77; public const int ASM_CVT_W_D = 78; public const int ASM_CVT_W_S = 79;
            public const int ASM_DADD = 80; public const int ASM_DADDI = 81; public const int ASM_DADDIU = 82; public const int ASM_DADDU = 83; public const int ASM_DDIV = 84;
            public const int ASM_DDIVU = 85; public const int ASM_DIV = 86; public const int ASM_DIV_D = 87; public const int ASM_DIV_S = 88; public const int ASM_DIVU = 89;
            public const int ASM_DMFC0 = 90; public const int ASM_DMFC1 = 91; public const int ASM_DMTC0 = 92; public const int ASM_DMTC1 = 93; public const int ASM_DMULT = 94;
            public const int ASM_DMULTU = 95; public const int ASM_DSLL = 96; public const int ASM_DSLL32 = 97; public const int ASM_DSLLV = 98; public const int ASM_DSRA = 99;
            public const int ASM_DSRA32 = 100; public const int ASM_DSRAV = 101; public const int ASM_DSRL = 102; public const int ASM_DSRL32 = 103; public const int ASM_DSRLV = 104;
            public const int ASM_DSUB = 105; public const int ASM_DSUBU = 106; public const int ASM_ERET = 107; public const int ASM_FLOOR_L_D = 108; public const int ASM_FLOOR_L_S = 109;
            public const int ASM_FLOOR_W_D = 110; public const int ASM_FLOOR_W_S = 111; public const int ASM_J = 112; public const int ASM_JAL = 113; public const int ASM_JALR = 114;
            public const int ASM_JR = 115; public const int ASM_LB = 116; public const int ASM_LBU = 117; public const int ASM_LD = 118; public const int ASM_LDC1 = 119;
            public const int ASM_LDL = 120; public const int ASM_LDR = 121; public const int ASM_LH = 122; public const int ASM_LHU = 123; public const int ASM_LL = 124;
            public const int ASM_LLD = 125; public const int ASM_LUI = 126; public const int ASM_LW = 127; public const int ASM_LWC1 = 128; public const int ASM_LWL = 129;
            public const int ASM_LWR = 130; public const int ASM_LWU = 131; public const int ASM_MFC0 = 132; public const int ASM_MFC1 = 133; public const int ASM_MFHI = 134;
            public const int ASM_MFLO = 135; public const int ASM_MOV_D = 136; public const int ASM_MOV_S = 137; public const int ASM_MTC0 = 138; public const int ASM_MTC1 = 139;
            public const int ASM_MTHI = 140; public const int ASM_MTLO = 141; public const int ASM_MUL_D = 142; public const int ASM_MUL_S = 143; public const int ASM_MULT = 144;
            public const int ASM_MULTU = 145; public const int ASM_NEG_D = 146; public const int ASM_NEG_S = 147; public const int ASM_NOR = 148; public const int ASM_OR = 149;
            public const int ASM_ORI = 150; public const int ASM_ROUND_L_D = 151; public const int ASM_ROUND_L_S = 152; public const int ASM_ROUND_W_D = 153; public const int ASM_ROUND_W_S = 154;
            public const int ASM_SB = 155; public const int ASM_SC = 156; public const int ASM_SCD = 157; public const int ASM_SD = 158; public const int ASM_SDC1 = 159;
            public const int ASM_SDL = 160; public const int ASM_SDR = 161; public const int ASM_SH = 162; public const int ASM_SLL = 163; public const int ASM_SLLV = 164;
            public const int ASM_SLT = 165; public const int ASM_SLTI = 166; public const int ASM_SLTIU = 167; public const int ASM_SLTU = 168; public const int ASM_SQRT_D = 169;
            public const int ASM_SQRT_S = 170; public const int ASM_SRA = 171; public const int ASM_SRAV = 172; public const int ASM_SRL = 173; public const int ASM_SRLV = 174;
            public const int ASM_SUB = 175; public const int ASM_SUB_D = 176; public const int ASM_SUB_S = 177; public const int ASM_SUBU = 178; public const int ASM_SW = 179;
            public const int ASM_SWC1 = 180; public const int ASM_SWL = 181; public const int ASM_SWR = 182; public const int ASM_SYNC = 183; public const int ASM_SYSCALL = 184;
            public const int ASM_TEQ = 185; public const int ASM_TEQI = 186; public const int ASM_TGE = 187; public const int ASM_TGEI = 188; public const int ASM_TGEIU = 189;
            public const int ASM_TGEU = 190; public const int ASM_TLBP = 191; public const int ASM_TLBR = 192; public const int ASM_TLBWI = 193; public const int ASM_TLBWR = 194;
            public const int ASM_TLT = 195; public const int ASM_TLTI = 196; public const int ASM_TLTIU = 197; public const int ASM_TLTU = 198; public const int ASM_TNE = 199;
            public const int ASM_TNEI = 200; public const int ASM_TRUNC_L_D = 201; public const int ASM_TRUNC_L_S = 202; public const int ASM_TRUNC_W_D = 203; public const int ASM_TRUNC_W_S = 204;
            public const int ASM_XOR = 205; public const int ASM_XORI = 206;
        }
    }
}
