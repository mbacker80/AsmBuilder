namespace AsmBuilder
{
    public static class Compression
    {
        public sealed record Section(uint Address, byte[] Data, uint Memory);
        public sealed record Packed(byte[] Info, byte[] Blob);

        private const uint Magic = 0x315A4443, Limit = 0x01FF0000,     // above the limit is the stack of the first thread
            WorkSpace = 0x26D0;                                     // what SelfUnpack.cds uses behind the blob

        public static Packed File(byte[] data, uint address) => Sections(0, [new(address, data, (uint)data.Length)]);

        public static Packed Program(byte[] elf)
        {
            var (entry, sections) = ReadElf(elf);
            return Sections(entry, sections);
        }

        private static Packed Sections(uint entry, List<Section> sections)
        {
            MemoryStream info = new(), blob = new();
            var w = new BinaryWriter(info);
            var packed = sections.Select(s => Shrink(s.Data)).ToList();
            w.Write(Magic); w.Write(entry); w.Write(sections.Count); w.Write(packed.Sum(p => p.Length + 15 & ~15));
            for (int i = 0; i < sections.Count; i++)
            {
                w.Write(sections[i].Address); w.Write(packed[i].Length); w.Write(sections[i].Data.Length); w.Write(sections[i].Memory);
                blob.Write(packed[i]);
                blob.Write(new byte[-packed[i].Length & 15]);
            }
            return new(info.ToArray(), blob.ToArray());
        }

        public static byte[] Elf(byte[] elf, uint? at)
        {
            var (entry, sections) = ReadElf(elf);
            sections.RemoveAll(s => s.Data.Length == 0);            // the program sets up such memory itself
            if (sections.Count == 0) throw new CompileError("pack", "The ELF file has nothing to load");
            var packed = Sections(entry, sections);
            uint start = at ?? sections.Max(s => s.Address + s.Memory) + 15 & ~15u, info = start + 0x30, blob = info + (uint)packed.Info.Length;
            uint end = blob + (uint)packed.Blob.Length;
            if ((start & 15) != 0) throw new CompileError("pack", $"{start:X8} is not a multiple of 16");
            if (end > Limit || end < start)
                throw new CompileError("pack", $"The packed program would end at {end:X8}, above {Limit:X8}: choose a free place with -at");
            foreach (var s in sections)
                if (start < s.Address + s.Memory && s.Address < end)
                    throw new CompileError("pack", $"The packed program at {start:X8}-{end:X8} overlaps the program's section at {s.Address:X8}-{s.Address + s.Memory:X8}");

            uint[] stub =
            [
                0x3C040000 | blob >> 16, 0x34840000 | blob & 0xFFFF,    // setreg a0, blob
                0x3C050000 | info >> 16, 0x34A50000 | info & 0xFFFF,    // setreg a1, info
                0x24060000,                                             // addiu a2, zero, 0
                0x24030100,                                             // addiu v1, zero, $100
                0x0000000C,                                             // syscall
                0x0440FFFF,                                             // bltz v0, itself: the data is damaged
                0,
                0x00400008,                                             // jr v0
                0, 0
            ];
            byte[] image = [.. stub.SelectMany(BitConverter.GetBytes), .. packed.Info, .. packed.Blob];
            return Compiler.WriteElf(start, [(start, image)], 8, 0x20924001, false);
        }

        public static byte[] SelfUnpacking(byte[] elf, uint? at, PackSet packs)
        {
            if (!IsProgram(elf) || BitConverter.ToUInt16(elf, 18) != 8) throw new CompileError("-self-unpack", "This is not a PlayStation 2 executable, and there is unpacking code for no other");
            var (entry, sections) = ReadElf(elf);
            uint start = at ?? sections.Max(s => s.Address + s.Memory) + 15 & ~15u;
            if ((start & 15) != 0) throw new CompileError("-self-unpack", $"{start:X8} is not a multiple of 16");
            var packed = Sections(entry, sections);
            byte[] image = [.. Unpacker(start, packs), .. packed.Info, .. packed.Blob];
            long end = start + (long)image.Length + WorkSpace;
            if (end > Limit) throw new CompileError("-self-unpack", $"The compressed program would end at {end:X8}, above {Limit:X8}: choose a free place with -at");
            foreach (var s in sections)
                if (start < s.Address + s.Memory && s.Address < end)
                    throw new CompileError("-self-unpack", $"The compressed program at {start:X8}-{end:X8} overlaps the program's section at {s.Address:X8}-{s.Address + s.Memory:X8}");
            return Compiler.WriteElf(start, [(start, image)], 8, 0x20924001, false, WorkSpace);
        }

        private static byte[] Unpacker(uint start, PackSet packs)
        {
            using var source = new StreamReader(typeof(Compression).Assembly.GetManifestResourceStream("SelfUnpack.cds"));
            var compiler = new Compiler(packs) { Start = packs.Find("r5900") ?? throw new CompileError("-self-unpack", "needs the language pack r5900") };
            compiler.Compile([new SourceFile("SelfUnpack.cds", $"address ${start:X8}\n{source.ReadToEnd()}")]);
            return compiler.Raw(start, null, 0);
        }

        public static bool IsProgram(byte[] f) => f.Length >= 0x34 && BitConverter.ToUInt32(f, 0) == 0x464C457F && f[4] == 1 && f[5] == 1 && BitConverter.ToUInt16(f, 16) == 2;

        private static (uint Entry, List<Section> Sections) ReadElf(byte[] f)
        {
            if (!IsProgram(f)) throw new CompileError("pack", "This is not a little endian 32 bit ELF program");
            uint table = BitConverter.ToUInt32(f, 0x1C);
            int size = BitConverter.ToUInt16(f, 0x2A), count = BitConverter.ToUInt16(f, 0x2C);
            var ret = new List<Section>();
            for (int i = 0; i < count; i++)
            {
                long h = table + (long)i * size;
                if (h + 0x20 > f.Length) throw new CompileError("pack", "The ELF file is cut off");
                uint Field(int n) => BitConverter.ToUInt32(f, (int)h + n);
                uint from = Field(4), stored = Field(16);
                if (Field(0) != 1 || (stored | Field(20)) == 0) continue;       // with nothing in the file it is memory to clear
                if ((long)from + stored > f.Length) throw new CompileError("pack", "The ELF file is cut off");
                ret.Add(new(Field(8), f[(int)from..(int)(from + stored)], Math.Max(stored, Field(20))));
            }
            if (ret.Count == 0) throw new CompileError("pack", "The ELF file has nothing to load");
            return (BitConverter.ToUInt32(f, 0x18), ret);
        }

        public static byte[] Unpack(byte[] f)
        {
            if (f.Length < 16 || BitConverter.ToUInt32(f, 0) != Magic) throw new CompileError("unpack", "This is not a packed file");
            long count = BitConverter.ToUInt32(f, 8), at = 16 + count * 16;
            if (at > f.Length) throw new CompileError("unpack", "The packed file is cut off");
            var ret = new MemoryStream();
            for (int i = 0; i < count; i++)
            {
                uint packed = BitConverter.ToUInt32(f, 16 + i * 16 + 4), size = BitConverter.ToUInt32(f, 16 + i * 16 + 8);
                if (at + packed > f.Length) throw new CompileError("unpack", "The packed file is cut off");
                byte[] section = packed == size ? f[(int)at..(int)(at + packed)] : Lzma.Decompress(f.AsSpan((int)at, (int)packed), (int)size);
                ret.Write(section ?? throw new CompileError("unpack", "The packed file is damaged"));
                at += packed + 15 & ~15L;
            }
            return ret.ToArray();
        }

        private static byte[] Shrink(byte[] data)
        {
            if (data.Length == 0) return data;
            byte[] packed = Lzma.Compress(data);
            if (packed.Length >= data.Length) return data;
            if (!data.AsSpan().SequenceEqual(Lzma.Decompress(packed, data.Length))) throw new CompileError("pack", "The compressed data does not unpack to the same bytes");
            return packed;
        }
    }
}
