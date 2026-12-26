using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class RSP
    {
        public static class OpIndexes
        {
            public const int ASM_ADD = 0; public const int ASM_ADDI = 1; public const int ASM_ADDIU = 2; public const int ASM_ADDU = 3; public const int ASM_AND = 4;
            public const int ASM_ANDI = 5; public const int ASM_BEQ = 6; public const int ASM_BGEZ = 7; public const int ASM_BGEZAL = 8; public const int ASM_BGTZ = 9;
            public const int ASM_BLEZ = 10; public const int ASM_BLTZ = 11; public const int ASM_BLTZAL = 12; public const int ASM_BNE = 13; public const int ASM_BREAK = 14;
            public const int ASM_CFC2 = 15; public const int ASM_CTC2 = 16; public const int ASM_J = 17; public const int ASM_JAL = 18; public const int ASM_JALR = 19;
            public const int ASM_JR = 20; public const int ASM_LB = 21; public const int ASM_LBU = 22; public const int ASM_LBV = 23; public const int ASM_LDV = 24;
            public const int ASM_LFV = 25; public const int ASM_LH = 26; public const int ASM_LHU = 27; public const int ASM_LHV = 28; public const int ASM_LLV = 29;
            public const int ASM_LPV = 30; public const int ASM_LQV = 31; public const int ASM_LRV = 32; public const int ASM_LSV = 33; public const int ASM_LTV = 34;
            public const int ASM_LUI = 35; public const int ASM_LUV = 36; public const int ASM_LW = 37; public const int ASM_LWL = 38; public const int ASM_LWR = 39;
            public const int ASM_LWV = 40; public const int ASM_MFC0 = 41; public const int ASM_MFC2 = 42; public const int ASM_MTC0 = 43; public const int ASM_MTC2 = 44;
            public const int ASM_NOR = 45; public const int ASM_OR = 46; public const int ASM_ORI = 47; public const int ASM_SB = 48; public const int ASM_SBV = 49;
            public const int ASM_SDV = 50; public const int ASM_SFV = 51; public const int ASM_SH = 52; public const int ASM_SHV = 53; public const int ASM_SLL = 54;
            public const int ASM_SLLV = 55; public const int ASM_SLT = 56; public const int ASM_SLTI = 57; public const int ASM_SLTIU = 58; public const int ASM_SLTU = 59;
            public const int ASM_SLV = 60; public const int ASM_SPV = 61; public const int ASM_SQV = 62; public const int ASM_SRA = 63; public const int ASM_SRAV = 64;
            public const int ASM_SRL = 65; public const int ASM_SRLV = 66; public const int ASM_SRV = 67; public const int ASM_SSV = 68; public const int ASM_STV = 69;
            public const int ASM_SUB = 70; public const int ASM_SUBU = 71; public const int ASM_SUV = 72; public const int ASM_SW = 73; public const int ASM_SWL = 74;
            public const int ASM_SWR = 75; public const int ASM_SWV = 76; public const int ASM_VABS = 77; public const int ASM_VADD = 78; public const int ASM_VADDC = 79;
            public const int ASM_VAND = 80; public const int ASM_VCH = 81; public const int ASM_VCL = 82; public const int ASM_VCR = 83; public const int ASM_VEQ = 84;
            public const int ASM_VGE = 85; public const int ASM_VLT = 86; public const int ASM_VMACF = 87; public const int ASM_VMACQ = 88; public const int ASM_VMACU = 89;
            public const int ASM_VMADH = 90; public const int ASM_VMADL = 91; public const int ASM_VMADM = 92; public const int ASM_VMADN = 93; public const int ASM_VMOV = 94;
            public const int ASM_VMRG = 95; public const int ASM_VMUDH = 96; public const int ASM_VMUDL = 97; public const int ASM_VMUDM = 98; public const int ASM_VMUDN = 99;
            public const int ASM_VMULF = 100; public const int ASM_VMULQ = 101; public const int ASM_VMULU = 102; public const int ASM_VNAND = 103; public const int ASM_VNE = 104;
            public const int ASM_VNOP = 105; public const int ASM_VNOR = 106; public const int ASM_VNXOR = 107; public const int ASM_VOR = 108; public const int ASM_VRCP = 109;
            public const int ASM_VRCPH = 110; public const int ASM_VRCPL = 111; public const int ASM_VRNDN = 112; public const int ASM_VRNDP = 113; public const int ASM_VRSQ = 114;
            public const int ASM_VRSQH = 115; public const int ASM_VRSQL = 116; public const int ASM_VSAR = 117; public const int ASM_VSUB = 118; public const int ASM_VSUBC = 119;
            public const int ASM_VXOR = 120; public const int ASM_XOR = 121; public const int ASM_XORI = 122;
        }
    }
}
