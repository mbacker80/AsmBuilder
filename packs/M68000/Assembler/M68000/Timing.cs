using System;

namespace Processors
{
    public static unsafe partial class M68000
    {
        // Base execution times are part of the decoded form (DecodeEntry.Cycles).
        // Components that depend on run-time state are added by the executing
        // core with the helpers below: branch outcome (Bcc/DBcc/Scc), shift count,
        // MOVEM register count, MULU/MULS/DIVU/DIVS operand values, BCHG/BCLR/BSET
        // register bit number and exception processing.

        // BCHG/BCLR/BSET on a data register: bit numbers 0-15 complete two clocks sooner.
        public static int BitRegisterAdjust(uint bit) => (bit & 31) < 16 ? -2 : 0;

        // DIVU execution time excluding the effective address (Jorge Cwik's
        // characterization of the MC68000 non-restoring divider).
        public static int DivuCycles(uint dividend, ushort divisor)
        {
            if ((dividend >> 16) >= divisor)
                return 10;
            int cycles = 38;
            uint shiftedDivisor = (uint)divisor << 16;
            for (int i = 0; i < 15; i++)
            {
                uint previous = dividend;
                dividend <<= 1;
                if ((int)previous < 0)
                    dividend -= shiftedDivisor;
                else
                {
                    cycles += 2;
                    if (dividend >= shiftedDivisor)
                    {
                        dividend -= shiftedDivisor;
                        cycles--;
                    }
                }
            }
            return cycles * 2;
        }

        public static int DivsCycles(int dividend, short divisor)
        {
            int cycles = dividend < 0 ? 7 : 6;
            uint absoluteDividend = (uint)Math.Abs((long)dividend);
            uint absoluteDivisor = (uint)Math.Abs((int)divisor);
            if ((absoluteDividend >> 15) >= absoluteDivisor)
                return (cycles + 2) * 2;
            uint quotient = absoluteDividend / absoluteDivisor;
            cycles += 55;
            if (divisor >= 0)
                cycles += dividend >= 0 ? -1 : 1;
            for (int i = 0; i < 15; i++)
            {
                if ((short)quotient >= 0)
                    cycles++;
                quotient <<= 1;
            }
            return cycles * 2;
        }

        // MULU: 38 + 2n, n = number of ones in the source word.
        public static int MuluCycles(uint source) => 38 + 2 * System.Numerics.BitOperations.PopCount(source & 0xFFFF);

        // MULS: 38 + 2n, n = number of 01/10 transitions in the source word with a zero appended.
        public static int MulsCycles(uint source)
        {
            uint shifted = (source & 0xFFFF) << 1;
            return 38 + 2 * System.Numerics.BitOperations.PopCount((shifted ^ (shifted >> 1)) & 0xFFFF);
        }

        // Exception processing time. Group 1 and trap-instruction exceptions
        // replace the instruction's execution time; arithmetic traps, interrupts
        // and bus/address errors are charged on top of the work already done.
        public static int ExceptionCycles(int vector, int executed)
        {
            return vector switch
            {
                4 or 8 or 9 or 10 or 11 => 34,
                5 => executed + 38,
                6 or 7 => executed + 30,
                >= 32 => 34,
                >= 24 => executed + 44,
                _ => executed + 50
            };
        }
    }
}
