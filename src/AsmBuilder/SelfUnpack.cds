/*
The code at the start of a self-unpacking PlayStation 2 executable (-self-unpack).

Behind it follow the description of the sections and the compressed data that Compression makes, and then
$26D0 bytes that it works in. It unpacks every section to its address, clears the rest of the section's memory, and jumps
to the program with a0 to a3, ra, gp and sp as it got them. It needs no stack. Of the system it uses only the
kernel's FlushCache, because what it has written is code.

The data is not checked: the compiler has unpacked it once already. Loops of six instructions or less have a nop in the
delay slot, or the EE may leave them too early.

s0  compressed data         s4  range           t4-t7  the last four distances, less 1
s1  where the next byte goes  s5  code
s2  end of the section's data s6  state
s3  probabilities           s7  start of the section
*/
define PROBABILITIES 4932       // 16 bit each: 1860 + (768 << 2)
define SAVE_A0 9864             // from s3, behind the probabilities
define SAVE_A1 9872
define SAVE_A2 9880
define SAVE_A3 9888
define SAVE_RA 9896
define LC 9904
define LP_MASK 9908
define PB_MASK 9912
define COUNT 9916
define SECTION 9920
define BLOB 9924
define MEMORY_END 9928

start:
    setreg t8, :packed_info
    lw t0, 8(t8)                // sections
    lw t1, 12(t8)               // size of the compressed data
    sll t2, t0, 4
    addiu t3, t8, 16
    addu t2, t3, t2
    addu s3, t2, t1
    sd a0, :SAVE_A0(s3)
    sd a1, :SAVE_A1(s3)
    sd a2, :SAVE_A2(s3)
    sd a3, :SAVE_A3(s3)
    sd ra, :SAVE_RA(s3)
    sw t0, :COUNT(s3)
    sw t3, :SECTION(s3)
    sw t2, :BLOB(s3)

// ---------------------------------------------------------------- one section
section:
    lw t0, :COUNT(s3)
    beq t0, zero, :finished
    addiu t0, t0, -1
    sw t0, :COUNT(s3)
    lw t3, :SECTION(s3)
    lw s0, :BLOB(s3)
    lw s1, 0(t3)                // address
    lw t1, 4(t3)                // compressed size
    lw t2, 8(t3)                // size
    lw t0, 12(t3)               // size in memory
    addiu t3, t3, 16
    sw t3, :SECTION(s3)
    addiu t3, t1, 15
    srl t3, t3, 4
    sll t3, t3, 4
    addu t3, s0, t3
    sw t3, :BLOB(s3)
    addu t0, s1, t0
    sw t0, :MEMORY_END(s3)
    addu s7, s1, zero
    addu s2, s1, t2
    bne t1, t2, :packed
    nop

stored:
    beq s1, s2, :clear
    nop
    lbu t0, 0(s0)
    addiu s0, s0, 1
    sb t0, 0(s1)
    addiu s1, s1, 1
    j :stored
    nop

packed:
    lbu t0, 0(s0)               // (pb * 5 + lp) * 9 + lc
    addiu t1, zero, 9
    divu t0, t1
    mfhi t2
    mflo t0
    sw t2, :LC(s3)
    addiu t1, zero, 5
    addiu t3, zero, 1
    divu t0, t1
    mfhi t2
    mflo t0
    sllv t2, t3, t2
    addiu t2, t2, -1
    sw t2, :LP_MASK(s3)
    sllv t0, t3, t0
    addiu t0, t0, -1
    sw t0, :PB_MASK(s3)
    lbu t0, 2(s0)
    lbu t1, 3(s0)
    lbu t2, 4(s0)
    lbu t3, 5(s0)
    sll t0, t0, 24
    sll t1, t1, 16
    sll t2, t2, 8
    or t0, t0, t1
    or t0, t0, t2
    or s5, t0, t3
    addiu s0, s0, 6
    addiu s4, zero, -1
    addu s6, zero, zero
    addu t4, zero, zero
    addu t5, zero, zero
    addu t6, zero, zero
    addu t7, zero, zero
    addiu t0, zero, 1024
    addiu t1, zero, :PROBABILITIES
    addu t2, s3, zero
probability:
    sh t0, 0(t2)
    addiu t2, t2, 2
    addiu t1, t1, -1
    bne t1, zero, :probability
    nop

// ---------------------------------------------------------------- what comes next: a literal or a match
next:
    beq s1, s2, :clear
    subu v1, s1, s7
    lw t0, :PB_MASK(s3)
    and a2, v1, t0              // a2: the low bits of the position
    sll t0, s6, 4
    addu t0, t0, a2
    sll t0, t0, 1
    jal :bit                    // IsMatch
    addu a0, s3, t0
    bne v0, zero, :match
    nop

    // The literal's table is chosen by the position and the byte before.
    subu v1, s1, s7
    beq v1, zero, :no_byte_before
    addu t1, zero, zero
    lbu t1, -1(s1)
no_byte_before:
    lw t0, :LP_MASK(s3)
    and v1, v1, t0
    lw t0, :LC(s3)
    sllv v1, v1, t0
    addiu t2, zero, 8
    subu t2, t2, t0
    srlv t1, t1, t2
    addu v1, v1, t1
    sll t0, v1, 10
    sll t1, v1, 9
    addu t0, t0, t1
    addu a3, s3, t0
    addiu a3, a3, 3720
    slti t0, s6, 7
    bne t0, zero, :literal_bit
    addiu v1, zero, 1

    // After a match: the byte at the last distance says which table, for as long as its bits are the same.
    subu t0, s1, t4
    lbu t8, -1(t0)
matched_bit:
    sll t8, t8, 1
    srl t9, t8, 8
    andi t9, t9, 1
    addiu t0, t9, 1
    sll t0, t0, 9
    addu t0, a3, t0
    sll t1, v1, 1
    jal :bit
    addu a0, t0, t1
    sll v1, v1, 1
    or v1, v1, v0
    bne v0, t9, :literal_bit
    slti t0, v1, 256
    bne t0, zero, :matched_bit
    nop
literal_bit:
    slti t0, v1, 256
    beq t0, zero, :literal_done
    sll t1, v1, 1
    jal :bit
    addu a0, a3, t1
    sll v1, v1, 1
    or v1, v1, v0
    j :literal_bit
    nop
literal_done:
    sb v1, 0(s1)
    addiu s1, s1, 1
    slti t0, s6, 4
    bne t0, zero, :state_zero
    slti t0, s6, 10
    bne t0, zero, :next
    addiu s6, s6, -3
    j :next
    addiu s6, s6, -3            // 6 in all
state_zero:
    j :next
    addu s6, zero, zero

match:
    sll t0, s6, 1
    addu t0, s3, t0
    jal :bit                    // IsRep
    addiu a0, t0, 384
    beq v0, zero, :new_distance
    nop

// ---------------------------------------------------------------- one of the last four distances
    sll t0, s6, 1
    addu t0, s3, t0
    jal :bit                    // IsRepG0
    addiu a0, t0, 408
    bne v0, zero, :not_the_last
    sll t0, s6, 4
    addu t0, t0, a2
    sll t0, t0, 1
    addu t0, s3, t0
    jal :bit                    // IsRep0Long
    addiu a0, t0, 480
    bne v0, zero, :repeat_length
    nop
    subu t0, s1, t4             // a single byte
    lbu t0, -1(t0)
    sb t0, 0(s1)
    addiu s1, s1, 1
    slti t0, s6, 7
    bne t0, zero, :next
    addiu s6, zero, 9
    j :next
    addiu s6, zero, 11
not_the_last:
    sll t0, s6, 1
    addu t0, s3, t0
    jal :bit                    // IsRepG1
    addiu a0, t0, 432
    beq v0, zero, :distance_taken
    addu t3, t5, zero
    sll t0, s6, 1
    addu t0, s3, t0
    jal :bit                    // IsRepG2
    addiu a0, t0, 456
    beq v0, zero, :third
    addu t3, t6, zero
    addu t3, t7, zero
    addu t7, t6, zero
third:
    addu t6, t5, zero
distance_taken:
    addu t5, t4, zero
    addu t4, t3, zero
repeat_length:
    jal :length
    addiu a3, s3, 2692
    slti t0, s6, 7
    bne t0, zero, :copy
    addiu s6, zero, 8
    j :copy
    addiu s6, zero, 11

// ---------------------------------------------------------------- a new distance
new_distance:
    addu t7, t6, zero
    addu t6, t5, zero
    addu t5, t4, zero
    jal :length
    addiu a3, s3, 1664
    slti t0, s6, 7
    bne t0, zero, :distance_slot
    addiu s6, zero, 7
    addiu s6, zero, 10
distance_slot:
    addiu t0, t8, -2
    slti t1, t0, 4
    bne t1, zero, :slot_table
    nop
    addiu t0, zero, 3
slot_table:
    sll t0, t0, 7
    addu t0, s3, t0
    addiu a0, t0, 864
    jal :tree
    addiu a1, zero, 64
    addu t4, v0, zero
    slti t0, v0, 4
    bne t0, zero, :copy
    nop
    srl a3, v0, 1
    addiu a3, a3, -1            // bits that follow
    andi t0, v0, 1
    ori t0, t0, 2
    sllv t4, t0, a3
    slti t0, v0, 14
    beq t0, zero, :far_distance
    subu t0, t4, v0
    sll t0, t0, 1
    addu t0, s3, t0
    j :low_bits
    addiu t3, t0, 1376
far_distance:
    addiu t0, zero, 1
    addiu t1, a3, -1
    sllv t9, t0, t1
direct_bit:                     // all but the last four have no probabilities
    srl t1, s4, 24
    bne t1, zero, :direct_half
    nop
    sll s4, s4, 8
    sll s5, s5, 8
    lbu t1, 0(s0)
    addiu s0, s0, 1
    or s5, s5, t1
direct_half:
    srl s4, s4, 1
    sltu t0, s5, s4
    bne t0, zero, :direct_zero
    nop
    subu s5, s5, s4
    addu t4, t4, t9
direct_zero:
    srl t9, t9, 1
    addiu t0, zero, 8
    bne t9, t0, :direct_bit
    nop
    addiu a3, zero, 4
    addiu t3, s3, 1632
low_bits:                       // a3 bits by the table t3, the lowest first
    addiu v1, zero, 1
    addiu t9, zero, 1
low_bit:
    sll t0, v1, 1
    jal :bit
    addu a0, t3, t0
    sll v1, v1, 1
    beq v0, zero, :low_zero
    or v1, v1, v0
    addu t4, t4, t9
low_zero:
    sll t9, t9, 1
    addiu a3, a3, -1
    bne a3, zero, :low_bit
    nop

// ---------------------------------------------------------------- t8 bytes from the distance t4
copy:
    subu t1, s1, t4
copy_byte:
    lbu t0, -1(t1)
    addiu t1, t1, 1
    sb t0, 0(s1)
    addiu s1, s1, 1
    addiu t8, t8, -1
    bne t8, zero, :copy_byte
    nop
    j :next
    nop

// ---------------------------------------------------------------- the rest of the section's memory
clear:
    lw t2, :MEMORY_END(s3)
clear_next:
    subu t0, t2, s1
    beq t0, zero, :section
    sltiu t0, t0, 8
    bne t0, zero, :clear_byte
    andi t1, s1, 7
    bne t1, zero, :clear_byte
    nop
    sd zero, 0(s1)
    j :clear_next
    addiu s1, s1, 8
clear_byte:
    sb zero, 0(s1)
    j :clear_next
    addiu s1, s1, 1

finished:
    addiu v1, zero, 100         // FlushCache: the data cache to memory
    addu a0, zero, zero
    syscall
    addiu v1, zero, 100         // and the instruction cache read again
    addiu a0, zero, 2
    syscall
    setreg t8, :packed_info
    lw t9, 4(t8)
    ld a0, :SAVE_A0(s3)
    ld a1, :SAVE_A1(s3)
    ld a2, :SAVE_A2(s3)
    ld a3, :SAVE_A3(s3)
    ld ra, :SAVE_RA(s3)
    jr t9
    nop

// ---------------------------------------------------------------- v0 = the next bit, by the probability at a0
bit:
    srl t1, s4, 24
    bne t1, zero, :bit_ready
    lhu t0, 0(a0)
    sll s4, s4, 8
    sll s5, s5, 8
    lbu t1, 0(s0)
    addiu s0, s0, 1
    or s5, s5, t1
bit_ready:
    srl t1, s4, 11
    multu t1, t0
    mflo t1
    sltu t2, s5, t1
    beq t2, zero, :bit_one
    nop
    addu s4, t1, zero
    addiu t2, zero, 2048
    subu t2, t2, t0
    srl t2, t2, 5
    addu t0, t0, t2
    sh t0, 0(a0)
    jr ra
    addu v0, zero, zero
bit_one:
    subu s4, s4, t1
    subu s5, s5, t1
    srl t2, t0, 5
    subu t0, t0, t2
    sh t0, 0(a0)
    jr ra
    addiu v0, zero, 1

// ---------------------------------------------------------------- v0 = a number below a1, by the table a0
tree:
    addu t9, ra, zero
    addu t3, a0, zero
    addiu v1, zero, 1
tree_bit:
    sll t0, v1, 1
    jal :bit
    addu a0, t3, t0
    sll v1, v1, 1
    or v1, v1, v0
    sltu t0, v1, a1
    bne t0, zero, :tree_bit
    nop
    jr t9
    subu v0, v1, a1

// ---------------------------------------------------------------- t8 = a length, by the tables a3
length:
    addu fp, ra, zero
    jal :bit
    addu a0, a3, zero
    bne v0, zero, :length_8
    sll t0, a2, 4
    addu t0, a3, t0
    addiu a0, t0, 4
    jal :tree
    addiu a1, zero, 8
    jr fp
    addiu t8, v0, 2
length_8:
    jal :bit
    addiu a0, a3, 2
    bne v0, zero, :length_16
    sll t0, a2, 4
    addu t0, a3, t0
    addiu a0, t0, 260
    jal :tree
    addiu a1, zero, 8
    jr fp
    addiu t8, v0, 10
length_16:
    addiu a0, a3, 516
    jal :tree
    addiu a1, zero, 256
    jr fp
    addiu t8, v0, 18

    memalign 16
packed_info:
