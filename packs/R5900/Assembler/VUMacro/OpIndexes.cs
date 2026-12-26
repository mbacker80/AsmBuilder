using System;
using System.Collections.Generic;
using System.Text;

namespace Processors
{
    public static class OpIndexes
    {
        public const int ASM_MACRO_BC2F = 0; public const int ASM_MACRO_BC2FL = 1; public const int ASM_MACRO_BC2T = 2; public const int ASM_MACRO_BC2TL = 3; public const int ASM_MACRO_CFC2 = 4; public const int ASM_MACRO_CTC2 = 5;
        public const int ASM_MACRO_LQC2 = 6; public const int ASM_MACRO_QMFC2 = 7; public const int ASM_MACRO_QMTC2 = 8; public const int ASM_MACRO_SQC2 = 9; public const int ASM_MACRO_VABS = 10;
        public const int ASM_MACRO_VADD = 11; public const int ASM_MACRO_VADDA = 12; public const int ASM_MACRO_VADDAi = 13; public const int ASM_MACRO_VADDAq = 14; public const int ASM_MACRO_VADDAw = 15;
        public const int ASM_MACRO_VADDAx = 16; public const int ASM_MACRO_VADDAy = 17; public const int ASM_MACRO_VADDAz = 18; public const int ASM_MACRO_VADDi = 19; public const int ASM_MACRO_VADDq = 20;
        public const int ASM_MACRO_VADDw = 21; public const int ASM_MACRO_VADDx = 22; public const int ASM_MACRO_VADDy = 23; public const int ASM_MACRO_VADDz = 24; public const int ASM_MACRO_VCALLMS = 25;
        public const int ASM_MACRO_VCALLMSR = 26; public const int ASM_MACRO_VCLIP = 27; public const int ASM_MACRO_VDIV = 28; public const int ASM_MACRO_VFTOI0 = 29; public const int ASM_MACRO_VFTOI12 = 30;
        public const int ASM_MACRO_VFTOI15 = 31; public const int ASM_MACRO_VFTOI4 = 32; public const int ASM_MACRO_VIADD = 33; public const int ASM_MACRO_VIADDI = 34; public const int ASM_MACRO_VIAND = 35;
        public const int ASM_MACRO_VILWR = 36; public const int ASM_MACRO_VIOR = 37; public const int ASM_MACRO_VISUB = 38; public const int ASM_MACRO_VISWR = 39; public const int ASM_MACRO_VITOF0 = 40;
        public const int ASM_MACRO_VITOF12 = 41; public const int ASM_MACRO_VITOF15 = 42; public const int ASM_MACRO_VITOF4 = 43; public const int ASM_MACRO_VLQD = 44; public const int ASM_MACRO_VLQI = 45;
        public const int ASM_MACRO_VMADD = 46; public const int ASM_MACRO_VMADDA = 47; public const int ASM_MACRO_VMADDAi = 48; public const int ASM_MACRO_VMADDAq = 49; public const int ASM_MACRO_VMADDAw = 50;
        public const int ASM_MACRO_VMADDAx = 51; public const int ASM_MACRO_VMADDAy = 52; public const int ASM_MACRO_VMADDAz = 53; public const int ASM_MACRO_VMADDi = 54; public const int ASM_MACRO_VMADDq = 55;
        public const int ASM_MACRO_VMADDw = 56; public const int ASM_MACRO_VMADDx = 57; public const int ASM_MACRO_VMADDy = 58; public const int ASM_MACRO_VMADDz = 59; public const int ASM_MACRO_VMAX = 60;
        public const int ASM_MACRO_VMAXi = 61; public const int ASM_MACRO_VMAXw = 62; public const int ASM_MACRO_VMAXx = 63; public const int ASM_MACRO_VMAXy = 64; public const int ASM_MACRO_VMAXz = 65;
        public const int ASM_MACRO_VMFIR = 66; public const int ASM_MACRO_VMINI = 67; public const int ASM_MACRO_VMINIi = 68; public const int ASM_MACRO_VMINIw = 69; public const int ASM_MACRO_VMINIx = 70;
        public const int ASM_MACRO_VMINIy = 71; public const int ASM_MACRO_VMINIz = 72; public const int ASM_MACRO_VMOVE = 73; public const int ASM_MACRO_VMR32 = 74; public const int ASM_MACRO_VMSUB = 75;
        public const int ASM_MACRO_VMSUBA = 76; public const int ASM_MACRO_VMSUBAi = 77; public const int ASM_MACRO_VMSUBAq = 78; public const int ASM_MACRO_VMSUBAw = 79; public const int ASM_MACRO_VMSUBAx = 80;
        public const int ASM_MACRO_VMSUBAy = 81; public const int ASM_MACRO_VMSUBAz = 82; public const int ASM_MACRO_VMSUBi = 83; public const int ASM_MACRO_VMSUBq = 84; public const int ASM_MACRO_VMSUBw = 85;
        public const int ASM_MACRO_VMSUBx = 86; public const int ASM_MACRO_VMSUBy = 87; public const int ASM_MACRO_VMSUBz = 88; public const int ASM_MACRO_VMTIR = 89; public const int ASM_MACRO_VMUL = 90;
        public const int ASM_MACRO_VMULA = 91; public const int ASM_MACRO_VMULAi = 92; public const int ASM_MACRO_VMULAq = 93; public const int ASM_MACRO_VMULAw = 94; public const int ASM_MACRO_VMULAx = 95;
        public const int ASM_MACRO_VMULAy = 96; public const int ASM_MACRO_VMULAz = 97; public const int ASM_MACRO_VMULi = 98; public const int ASM_MACRO_VMULq = 99; public const int ASM_MACRO_VMULw = 100;
        public const int ASM_MACRO_VMULx = 101; public const int ASM_MACRO_VMULy = 102; public const int ASM_MACRO_VMULz = 103; public const int ASM_MACRO_VNOP = 104; public const int ASM_MACRO_VOPMSUB = 105;
        public const int ASM_MACRO_VOPMULA = 106; public const int ASM_MACRO_VRGET = 107; public const int ASM_MACRO_VRINIT = 108; public const int ASM_MACRO_VRNEXT = 109; public const int ASM_MACRO_VRSQRT = 110;
        public const int ASM_MACRO_VRXOR = 111; public const int ASM_MACRO_VSQD = 112; public const int ASM_MACRO_VSQI = 113; public const int ASM_MACRO_VSQRT = 114; public const int ASM_MACRO_VSUB = 115;
        public const int ASM_MACRO_VSUBA = 116; public const int ASM_MACRO_VSUBAi = 117; public const int ASM_MACRO_VSUBAq = 118; public const int ASM_MACRO_VSUBAw = 119; public const int ASM_MACRO_VSUBAx = 120;
        public const int ASM_MACRO_VSUBAy = 121; public const int ASM_MACRO_VSUBAz = 122; public const int ASM_MACRO_VSUBi = 123; public const int ASM_MACRO_VSUBq = 124; public const int ASM_MACRO_VSUBw = 125;
        public const int ASM_MACRO_VSUBx = 126; public const int ASM_MACRO_VSUBy = 127; public const int ASM_MACRO_VSUBz = 128; public const int ASM_MACRO_VWAITQ = 129; public static readonly string[] Instr = {
            "BC2F", "BC2FL", "BC2T", "BC2TL", "CFC2", "CTC2", "LQC2", "QMFC2", "QMTC2", "SQC2", "VABS", "VADD", "VADDA", "VADDAi", "VADDAq", "VADDAw", "VADDAx", "VADDAy", "VADDAz", "VADDi", "VADDq",
            "VADDw", "VADDx", "VADDy", "VADDz", "VCALLMS", "VCALLMSR", "VCLIP", "VDIV", "VFTOI0", "VFTOI12", "VFTOI15", "VFTOI4", "VIADD", "VIADDI", "VIAND", "VILWR", "VIOR", "VISUB", "VISWR", "VITOF0",
            "VITOF12", "VITOF15", "VITOF4", "VLQD", "VLQI", "VMADD", "VMADDA", "VMADDAi", "VMADDAq", "VMADDAw", "VMADDAx", "VMADDAy", "VMADDAz", "VMADDi", "VMADDq", "VMADDw", "VMADDx", "VMADDy", "VMADDz", "VMAX",
            "VMAXi", "VMAXw", "VMAXx", "VMAXy", "VMAXz", "VMFIR", "VMINI", "VMINIi", "VMINIw", "VMINIx", "VMINIy", "VMINIz", "VMOVE", "VMR32", "VMSUB", "VMSUBA", "VMSUBAi", "VMSUBAq", "VMSUBAw", "VMSUBAx",
            "VMSUBAy", "VMSUBAz", "VMSUBi", "VMSUBq", "VMSUBw", "VMSUBx", "VMSUBy", "VMSUBz", "VMTIR", "VMUL", "VMULA", "VMULAi", "VMULAq", "VMULAw", "VMULAx", "VMULAy", "VMULAz", "VMULi", "VMULq", "VMULw",
            "VMULx", "VMULy", "VMULz", "VNOP", "VOPMSUB", "VOPMULA", "VRGET", "VRINIT", "VRNEXT", "VRSQRT", "VRXOR", "VSQD", "VSQI", "VSQRT", "VSUB", "VSUBA", "VSUBAi", "VSUBAq", "VSUBAw", "VSUBAx",
            "VSUBAy", "VSUBAz", "VSUBi", "VSUBq", "VSUBw", "VSUBx", "VSUBy", "VSUBz", "VWAITQ" };
    }
}
