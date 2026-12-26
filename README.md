# AsmBuilder

A command line compiler and disassembler for `.cds` source: assembly with functions, conditions, loops, strings and
resources, for 24 processors from the NES to the PlayStation 2. The language was first developed in CodeDesigner 3.
AsmBuilder is a standalone compiler for it.

- Writes raw images, ELF files, code lines and label maps.
- Turns raw images and ELF files back into source that compiles to the same bytes.
- Makes libraries of compiled functions, and compressed PlayStation 2 programs that unpack themselves.
- Each processor is a language pack, a DLL that can be updated or added on its own.

## Getting started

It needs the .NET 10 SDK.

    git clone https://github.com/mbacker80/AsmBuilder
    cd AsmBuilder
    dotnet build -c Release

The compiler is `bin\Release\AsmBuilder.exe`, with the language packs in `bin\Release\packs`.

```
// hello.cds
.processor r5900
address $00100000

main:
    call add(40, 2)
    a0 = v0
done:
    goto :done

fnc add(EE a0, EE a1)
{
    addu v0, a0, a1                // assembly
    if (v0 > 100)
        v0 = 100
    return v0
}
```

    AsmBuilder -elf hello.elf -map hello.map hello.cds

A source can say what it is for in its first line, `.processor r5900`, and then needs no option for it. Without that line
it is for the processor that `-cpu` names, and without `-cpu` for the PlayStation 2's.

## Command line

    AsmBuilder [options] file.cds [more.cds ...]

All files compile as one project. Without `-o`, `-elf`, `-codes` or `-map`, the code lines are printed.

| Option | Meaning |
| --- | --- |
| `-cpu name` | The processor of files that do not name one with `.processor`. `-iop` is short for `-cpu iop`. |
| `-o file` | A raw image. |
| `-base addr`, `-size n`, `-fill byte` | First address, exact size and unused bytes of the raw image. |
| `-elf file` | An ELF executable. |
| `-codes file` | Code lines: `2aaaaaaa vvvvvvvv` for a word, type 1 for two bytes, type 0 for one. |
| `-map file` | The addresses of all labels. |
| `-lib folder` | Where `import` looks for libraries. |
| `-cdl file` | Makes a [library](#libraries). |
| `-dis file` | [Disassembles](#disassembling). |
| `-packed` | With `-elf`: a compressed executable that [the PX86 BIOS unpacks](#compressed-programs-and-files). |
| `-self-unpack` | With `-elf`: a compressed executable that [unpacks itself](#compressed-programs-and-files). |
| `-pack file`, `-unpack file` | [Compresses](#compressed-programs-and-files) a file, and the way back. |
| `-strict` | Warnings are errors. |
| `-q` | Prints only errors and warnings. |
| `-langs` | Lists the language packs. |
| `-install file` | Adds or updates a language pack. |

Numbers are written `1234`, `$4D2` or `0x4D2`. Run it without arguments for all options.

## Language

| Statement | Meaning |
| --- | --- |
| `name:` | A label. `:name` is its address, `:name+4` one behind it. |
| `address $00100000` | Where the code after it goes. |
| `.processor name` | The processor of the code from here on. With `{` and `}` behind it, only of [what is in them](#several-processors-in-one-file). `processor name` is the same. |
| `define NAME $20` | A name for a number, used as `:NAME`. |
| `a0 = 5` `a0 = a1` | Sets a register. |
| `a0 += 4` `-=` `++` `--` `<<` `>>` | Arithmetic with a register or number. `<<<`, `>>>`, `<<32` and `>>32` are the 64 bit shifts of MIPS. |
| `setreg a0, $12345678` | Sets a register to any number, or to an address: `setreg a0, :name`. |
| `setfloat f1, 5` `setfpr f1, $3f800000` | Sets a float register to a number, or to its bits. |
| `if (a0 == 1)` ... `else if` ... `else` | With `==`, `!=`, `<`, `<=`, `>`, `>=`. `if (a0)` is true when it is not zero. |
| `while (a0 != 0)` `for (s0 = 0; s0 < 10; s0++)` | Loops. `while (1)` has no end. |
| `switch (a0)` with `case 1` and `default` | Every case has its own braces. |
| `break` `break 1` | Leaves the loop or case, or the one around it. |
| `goto :name` | A jump. |
| `fnc name(EE a0, EE a1) \s0, s1` | A function, with the registers that it saves. `REG` works for every processor. |
| `call name(5, :text)` `return v0` | Calls a function, and returns from one. |
| `extern $00100000 name(EE a0)` | A function that is somewhere else already. |
| `string name "text\n"` `print "text"` | A string behind the code, or right here. |
| `.byte 1, 2` `.half 1` `.word :name` | Data, in the byte order of the processor. |
| `hexcode $deadbeef` `hexfloat 1.5` | One word, or one float. |
| `alloc name $40` `padding $10` | Empty space behind the code, or right here. |
| `memalign 16` | The next address that is a multiple of it. |
| `resource %here name "file"` | A file as it is, with `name.size` and `name.end`. `%next` packs files closely, `%append` puts it behind the code. |
| `import name` | Uses a library. |
| `hook name $00200000 -jal` | Writes a jump to `name` there: `-j`, `-jal` or `-pointer`. |
| `resource.path "folder"` | Where the files of `resource` are. |
| `elf.entry :main` | Where the ELF file starts. |
| `code 20100000 00000000` | One code line. |
| `// text` `/* text */` | Comments. |

Everything else is an instruction of the processor.

**Hex numbers of up to four digits are signed**: `a0 = $fffb` is -5, on every processor. Only `address`, `define`,
`hexcode` and `elf.entry` read them unsigned. Instructions in a processor's own syntax have their own rules.

## Several processors in one file

`.processor` changes the processor up to the next `.processor`. With braces it is changed only between them, and is what
it was before behind them:

```
.processor x86

Start16:
    .processor x86-16
    {
        cli
        lgdt cs:[$ffc0], GdtPointer
        mov eax, cr0
        or eax, 1
        mov cr0, eax
        jmp far $0008:Start32
    }

Start32:
    mov esp, $00080000          // x86 again
```

Braces may be inside of others, and inside of functions. Labels are the same for all of them.

## Processors

| Pack | Also called | Processor |
| --- | --- | --- |
| `r5900` | `ee`, `ps2` | PlayStation 2 Emotion Engine with COP1 and VU macro mode. The default. |
| `r3000a` | `iop`, `r3000`, `ps1` | PlayStation with its GTE, PlayStation 2 I/O processor |
| `vr4300` | `n64`, `r4300` | Nintendo 64 |
| `rsp` | | Nintendo 64 signal processor |
| `arm7tdmi` | `arm`, `gba` | Game Boy Advance, ARM code |
| `arm7tdmi-thumb` | `thumb`, `gba-thumb` | Game Boy Advance, Thumb code |
| `arm946es`, `arm946es-thumb` | `arm9`, `nds`; `arm9-thumb`, `nds-thumb` | Nintendo DS main processor |
| `armv3` | `arm60` | ARMv3 |
| `gekko` | `ppc`, `gamecube`, `wii` | GameCube and Wii |
| `sh2`, `sh4` | `saturn`; `dreamcast` | Saturn, Dreamcast |
| `m68000` | `68k`, `genesis`, `megadrive` | Genesis / Mega Drive |
| `x86` | `x86-32`, `ia32`, `xbox` | 32 bit x86 with x87, MMX and SSE |
| `x86-16` | `ia16` | The same in 16 bit code: real mode, boot code, DOS |
| `z80` | `sms`, `gamegear` | Master System, Game Gear |
| `sm83` | `gb`, `gbc`, `lr35902` | Game Boy |
| `m6502` | `6502`, `nes` | NES |
| `w65c816` | `65816`, `snes` | Super Nintendo |
| `spc700` | `snes-apu` | Super Nintendo sound processor |
| `gsu` | `superfx` | Super FX in Super Nintendo cartridges |
| `dsp16` | `gc-dsp` | GameCube and Wii sound processor |
| `upd77c25`, `upd96050` | `dsp1`; `st010` | DSP-1 to DSP-4, ST010 and ST011 in Super Nintendo cartridges |

## Disassembling

`-dis` writes a raw image or an ELF file as source, for any pack. Compiled again, it gives the same bytes.

    AsmBuilder -dis kernel.bin -cpu ps2 -base $80000000 -o kernel.cds
    AsmBuilder -dis game.elf -o game.cds
    AsmBuilder -dis game.gba -cpu gba -base $08000000 -entry $08000000 -entry $080001A4:thumb -o game.cds

```
_B_80000410:
    sq      zero, $0000(t0)
    bne     t0, t1, :_B_80000410
    addiu   t0, t0, $0010
    jal     :_FNC_800030D4
    nop
    j       :_J_8000077C
    lw      k0, $0000(t0)
```

- Every address that a branch, jump or call names is a label with that address in its name, so code can be put in or
  taken out. What names the address first gives the letters:

  | Label | First named by |
  | --- | --- |
  | `_B_` | a branch |
  | `_J_` | a jump |
  | `_FNC_` | a call, or `-entry` |
  | `_D_` | a load, a store or an address from the program counter |
  | `_L_` | something that goes into the middle of the instruction there: `:_L_00100+1` |

  The number is the address as the processor counts it: in words on the GameCube DSP and the NEC processors. Addresses
  outside of the file are defined at the top.
- Addresses in registers, in data and in absolute loads and stores stay numbers. After changing the length of the code,
  those that point behind the change have to be corrected by hand.
- Code is followed from `-entry`, or from the ELF file's entry or the first address. The rest is read as code where it
  looks like it, and is data where it does not: `.word`, `.byte`, `print` for strings and `padding` for zeros. Name more
  entries if that goes wrong. With `-follow` everything that is not reached is data.
- `-entry address:pack` is for code of another pack: `:thumb` in a Game Boy Advance game. `blx` changes over by itself.
- `-skip` and `-size` choose a part of the file: a header to leave out, or one bank.
- `-comments` puts the address and the bytes behind each line.
- An instruction whose bytes no text gives, like one with unused bits set, is written as data with its text behind it.
- On the 65816, `sep` and `rep` are followed, and the registers start with 8 bits.

## Libraries

A library (`.cdl`) holds functions and data that are already compiled, for any pack. Programs import from it without
compiling its sources again.

    AsmBuilder -cpu gba -cdl lib\video.cdl video.cds fonts.cds
    AsmBuilder -cpu gba -lib lib -base $08000000 -o game.bin main.cds

```
import video

call clear(0)               // a function of the library
r1 = :font                  // or data
```

- A program gets the functions that it calls and what else it names, and what these need themselves. The rest of the
  library stays out. What the program defines itself is not imported.
- The code goes behind the program's own, at whatever address that is.
- A library is for the processors it was compiled for. One made from sources with several `.processor` lines has code for
  each. Calls go to functions of the same pack only.
- Sources of a library may `import` too: the program then imports from both libraries.
- `define` and `extern` are kept. `address` is ignored, and `hook`, code lines and resources at a fixed address are
  errors.
- Code outside of functions and data are imported as one piece, from one function to the next.

## Compressed programs and files

A **self-unpacking executable** has the code in it that unpacks and starts it. `-self-unpack` makes one:

    AsmBuilder -self-unpack -elf game.elf main.cds            # compiles to one
    AsmBuilder -self-unpack -elf small.elf -pack old.elf      # makes one from an existing executable

- It is for PlayStation 2 executables. It runs like any other, and needs nothing but the console's own kernel.
- The new executable is loaded above the memory of the program that it unpacks; `-at` puts it somewhere else. Besides
  the compressed data it needs about 12 KB there until the program starts, for its code and tables.
- The program gets the arguments, stack and return address that the executable was started with.

**An executable for the PX86 BIOS** is smaller by the unpacking code: the BIOS does it. `-packed` makes one from source, and
`-pack` with `-elf` from an existing executable:

    AsmBuilder -packed -elf game.elf main.cds
    AsmBuilder -pack old.elf -elf small.elf

It calls system call `$100` of the [PX86 BIOS](https://github.com/FatalityDevelopment/PX86-PS2Bios), `Unpack(blob, info,
address)`. No other PS2 BIOS has that call, so it runs only with this one. `-at` moves it too.

**Compressed data alone** is what `-pack` with `-o` makes, from any file. No unpacking code is in it: `-unpack`, the
PX86 BIOS's `Unpack` or a decoder of your own reads it.

    AsmBuilder -pack data.bin -o data.pak
    AsmBuilder -pack data.bin -o data.blob -info data.info    # the description in a file of its own
    AsmBuilder -unpack data.pak -o data.bin

The compression is LZMA. [Lzma.cs](src/AsmBuilder/Lzma.cs) has a decoder in C#, and
[SelfUnpack.cds](src/AsmBuilder/SelfUnpack.cds) the one of the executables, in assembly.

The description is 16 bytes: `CDZ1`, the entry point (0 for a file), the number of sections and the size of the compressed
data. 16 bytes for each section follow: address (`-at`), compressed size, size, and size in memory. A file is one section;
an ELF program has those that it loads. In the compressed data each section starts at a multiple of 16. A section that
does not get smaller is stored as it is, with both sizes the same. A `.pak` file is the description with the data behind it.

## Source

    src\AsmBuilder      the compiler
    src\Sdk             AsmBuilder.Sdk.dll, what a pack is made with
    packs               the packs, one project each; packs\Shared is what processors of a family have in common

## License

GNU General Public License, version 3: see [LICENSE](LICENSE).
