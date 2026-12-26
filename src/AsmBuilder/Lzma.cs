namespace AsmBuilder
{
    public static class Lzma
    {
        private const int MaxLen = 273, Block = 4096, Infinity = 1 << 30, Refresh = 256;
        private const int IsMatch = 0, IsRep = 192, IsRepG0 = 204, IsRepG1 = 216, IsRepG2 = 228, IsRep0Long = 240, Slots = 432,
            Special = 688, Align = 816, Len = 832, RepLen = 1346, Literal = 1860;

        public static byte[] Compress(byte[] data)
        {
            (int, int, int)[] settings = [(0, 2, 2), (2, 0, 2), (0, 0, 0), (2, 0, 0)];      // code, mixed, text
            var tries = new byte[settings.Length][];
            Parallel.For(0, settings.Length, k => tries[k] = new Encoder(data, settings[k].Item1, settings[k].Item2, settings[k].Item3).Run());
            return tries.MinBy(t => t.Length);
        }

        private static int AfterLiteral(int s) => s < 4 ? 0 : s < 10 ? s - 3 : s - 6;

        private sealed class Encoder(byte[] d, int lc, int lp, int pb)
        {
            private struct Node
            {
                public int Price, From, Back, Length, Tail;                 // Back: -1 a literal, 0 to 3 a repeat, 4 + distance. Tail: then a literal and
                public int State, R0, R1, R2, R3;                           // a repeat of this length
            }

            private readonly ushort[] p = NewProbabilities(lc + lp);
            private readonly Node[] nodes = new Node[Block + 2 * MaxLen + 4];
            private readonly int[] foundLen = new int[MaxLen + 1], foundDist = new int[MaxLen + 1];
            private readonly int[,,] lenPrice = new int[2, 16, MaxLen + 1];
            private readonly int[,] slotPrice = new int[4, 64], nearPrice = new int[4, 128];
            private readonly int[] alignPrice = new int[16];
            private readonly MemoryStream o = new();
            private readonly int pbMask = (1 << pb) - 1, lpMask = (1 << lp) - 1;
            private int state, r0, r1, r2, r3;

            private ulong low; private uint range = 0xFFFFFFFF; private byte cache; private long waiting = 1;

            private void Shift()
            {
                if (low < 0xFF000000 || low > 0xFFFFFFFF)
                {
                    byte carry = (byte)(low >> 32), b = cache;
                    do { o.WriteByte((byte)(b + carry)); b = 0xFF; } while (--waiting != 0);
                    cache = (byte)(low >> 24);
                }
                waiting++;
                low = (low & 0x00FFFFFF) << 8;
            }

            private void Bit(int i, int bit)
            {
                uint bound = (range >> 11) * p[i];
                if (bit == 0) { range = bound; p[i] += (ushort)(2048 - p[i] >> 5); }
                else { low += bound; range -= bound; p[i] -= (ushort)(p[i] >> 5); }
                while (range < 1 << 24) { range <<= 8; Shift(); }
            }

            private void Direct(int value, int bits)
            {
                while (--bits >= 0)
                {
                    range >>= 1;
                    if ((value >> bits & 1) != 0) low += range;
                    while (range < 1 << 24) { range <<= 8; Shift(); }
                }
            }

            private void Tree(int at, int bits, int value)
            {
                for (int m = 1; --bits >= 0;) { int b = value >> bits & 1; Bit(at + m, b); m = m << 1 | b; }
            }

            private void Reverse(int at, int bits, int value)
            {
                for (int m = 1; --bits >= 0; value >>= 1) { int b = value & 1; Bit(at + m, b); m = m << 1 | b; }
            }

            private static readonly int[] BitPrice = Enumerable.Range(0, 128).Select(k => (int)Math.Round(-16 * Math.Log2((k * 16 + 8) / 2048.0))).ToArray();
            private int Price(int i, int bit) => BitPrice[(bit == 0 ? p[i] : 2048 - p[i]) >> 4];
            private int TreePrice(int at, int bits, int value)
            {
                int sum = 0;
                for (int m = 1; --bits >= 0;) { int b = value >> bits & 1; sum += Price(at + m, b); m = m << 1 | b; }
                return sum;
            }
            private int ReversePrice(int at, int bits, int value)
            {
                int sum = 0;
                for (int m = 1; --bits >= 0; value >>= 1) { int b = value & 1; sum += Price(at + m, b); m = m << 1 | b; }
                return sum;
            }

            private void RefreshPrices()
            {
                for (int c = 0; c < 2; c++)
                    for (int s = 0; s <= pbMask; s++)
                    {
                        int at = c == 0 ? Len : RepLen, first = Price(at, 0), second = Price(at, 1) + Price(at + 1, 0), third = Price(at, 1) + Price(at + 1, 1);
                        for (int l = 0; l < 8; l++)
                        {
                            lenPrice[c, s, l + 2] = first + TreePrice(at + 2 + s * 8, 3, l);
                            lenPrice[c, s, l + 10] = second + TreePrice(at + 130 + s * 8, 3, l);
                        }
                        for (int l = 0; l < 256; l++) lenPrice[c, s, l + 18] = s > 0 ? third + lenPrice[c, 0, l + 18] - (Price(at, 1) + Price(at + 1, 1)) : third + TreePrice(at + 258, 8, l);
                    }
                for (int k = 0; k < 16; k++) alignPrice[k] = ReversePrice(Align, 4, k);
                for (int n = 0; n < 4; n++)
                {
                    for (int s = 0; s < 64; s++) slotPrice[n, s] = TreePrice(Slots + n * 64, 6, s) + (s >= 14 ? ((s >> 1) - 5) * 16 : 0);
                    for (int dist = 0; dist < 128; dist++)
                    {
                        int s = Slot(dist), bits = (s >> 1) - 1;
                        nearPrice[n, dist] = slotPrice[n, s] + (s < 4 ? 0 : ReversePrice(Special + ((2 | s & 1) << bits) - s, bits, dist & (1 << bits) - 1));
                    }
                }
            }

            private static int Slot(int dist)
            {
                if (dist < 4) return dist;
                int top = 31 - System.Numerics.BitOperations.LeadingZeroCount((uint)dist);
                return top << 1 | dist >> top - 1 & 1;
            }
            private int DistPrice(int dist, int len)
            {
                int n = Math.Min(len - 2, 3);
                return dist < 128 ? nearPrice[n, dist] : slotPrice[n, Slot(dist)] + alignPrice[dist & 15];
            }
            private int LiteralAt(int pos) => Literal + 768 * (((pos & lpMask) << lc) + ((pos == 0 ? 0 : d[pos - 1]) >> 8 - lc));

            private int LiteralPrice(int pos, int st, int rep)
            {
                int at = LiteralAt(pos), value = d[pos], sum = 0, m = 1, bits = 8;
                if (st >= 7)
                    for (int match = d[pos - rep - 1]; bits > 0;)
                    {
                        int mb = match >> --bits & 1, b = value >> bits & 1;
                        sum += Price(at + (1 + mb << 8) + m, b); m = m << 1 | b;
                        if (mb != b) break;
                    }
                while (bits > 0) { int b = value >> --bits & 1; sum += Price(at + m, b); m = m << 1 | b; }
                return sum;
            }

            private int RepPrice(int k, int st, int ps)                     // without the length
            {
                if (k == 0) return Price(IsRepG0 + st, 0) + Price(IsRep0Long + (st << 4) + ps, 1);
                int sum = Price(IsRepG0 + st, 1);
                return k == 1 ? sum + Price(IsRepG1 + st, 0) : sum + Price(IsRepG1 + st, 1) + Price(IsRepG2 + st, k - 2);
            }

            private readonly int[] head2 = Filled(1 << 16), head3 = Filled(1 << 16), head4 = Filled(1 << 18), son = new int[2 * d.Length];
            private static int[] Filled(int n) { var a = new int[n]; Array.Fill(a, -1); return a; }

            private int Same(int a, int b, int from, int limit) { while (from < limit && d[a + from] == d[b + from]) from++; return from; }

            private int Find(int pos)                                       // longer and longer matches, each at the smallest distance
            {
                int limit = Math.Min(MaxLen, d.Length - pos), count = 0, best = 1;
                if (limit < 4) return 0;
                int h2 = d[pos] | d[pos + 1] << 8;
                int h3 = (int)((uint)(h2 | d[pos + 2] << 16) * 2654435761 >> 16), h4 = (int)((uint)(h2 | d[pos + 2] << 16 | d[pos + 3] << 24) * 2654435761 >> 14);
                int c2 = head2[h2], c3 = head3[h3], cur = head4[h4];
                head2[h2] = head3[h3] = head4[h4] = pos;
                if (c2 >= 0) { best = Same(c2, pos, 2, limit); foundLen[count] = best; foundDist[count++] = pos - c2 - 1; }
                if (c3 >= 0 && c3 != c2) { int l = Same(c3, pos, 0, limit); if (l > best) { best = l; foundLen[count] = l; foundDist[count++] = pos - c3 - 1; } }
                int right = pos * 2 + 1, left = pos * 2, lenR = 0, lenL = 0;
                for (int depth = 400; ; depth--)
                {
                    if (cur < 0 || depth == 0) { son[right] = son[left] = -1; return count; }
                    int pair = cur * 2, len = Same(cur, pos, Math.Min(lenR, lenL), limit);
                    if (len > best) { best = len; foundLen[count] = len; foundDist[count++] = pos - cur - 1; }
                    if (len == limit) { son[left] = son[pair]; son[right] = son[pair + 1]; return count; }
                    if (d[cur + len] < d[pos + len]) { son[left] = cur; left = pair + 1; cur = son[left]; lenL = len; }
                    else { son[right] = cur; right = pair; cur = son[right]; lenR = len; }
                }
            }

            private void Reach(int to, int price, int from, int back, int length, int tail)
            {
                while (furthest < to) nodes[++furthest].Price = Infinity;
                ref Node n = ref nodes[to];
                if (price < n.Price) { n.Price = price; n.From = from; n.Back = back; n.Length = length; n.Tail = tail; }
            }
            private int furthest;

            private void Arrive(ref Node n)                                 // state and distances after the best way here
            {
                ref Node f = ref nodes[n.From];
                (n.State, n.R0, n.R1, n.R2, n.R3) = (f.State, f.R0, f.R1, f.R2, f.R3);
                if (n.Back < 0) n.State = AfterLiteral(n.State);
                else if (n.Back == 0) n.State = n.Length == 1 ? (n.State < 7 ? 9 : 11) : n.State < 7 ? 8 : 11;
                else if (n.Back < 4)
                {
                    n.State = n.State < 7 ? 8 : 11;
                    (n.R0, n.R1, n.R2, n.R3) = n.Back == 1 ? (n.R1, n.R0, n.R2, n.R3) : n.Back == 2 ? (n.R2, n.R0, n.R1, n.R3) : (n.R3, n.R0, n.R1, n.R2);
                }
                else { n.State = n.State < 7 ? 7 : 10; (n.R0, n.R1, n.R2, n.R3) = (n.Back - 4, n.R0, n.R1, n.R2); }
                if (n.Tail > 0) n.State = 8;                                // a literal leads to a state below 7, then a repeat
            }

            private void TryTail(int pos, int i, int price, int st, int rep, int back, int length)
            {
                int at = pos + length, room = Math.Min(MaxLen, d.Length - at - 1);
                if (room < 2 || at + 1 - rep - 1 < 0 || d[at + 1] != d[at - rep] || d[at + 2] != d[at + 1 - rep]) return;
                int len = Same(at - rep, at + 1, 2, room);
                price += Price(IsMatch + (st << 4) + (at & pbMask), 0) + LiteralPrice(at, st, rep);
                st = AfterLiteral(st);
                int ps = at + 1 & pbMask;
                price += Price(IsMatch + (st << 4) + ps, 1) + Price(IsRep + st, 1) + RepPrice(0, st, ps) + lenPrice[1, ps, len];
                Reach(i + length + 1 + len, price, i, back, length, len);
            }

            public byte[] Run()
            {
                int pos = 0, fresh = 0;
                while (pos < d.Length)
                {
                    if (pos >= fresh) { RefreshPrices(); fresh = pos + Refresh; }
                    nodes[0] = new Node { State = state, R0 = r0, R1 = r1, R2 = r2, R3 = r3 };
                    furthest = 0;
                    int i = 0;
                    for (; ; i++)
                    {
                        ref Node n = ref nodes[i];
                        if (i > 0) { Arrive(ref n); if (i == furthest || i >= Block) break; }
                        int here = pos + i, st = n.State, ps = here & pbMask, rest = Math.Min(MaxLen, d.Length - here);
                        int count = Find(here), longest = count > 0 ? foundLen[count - 1] : 0;
                        int price = n.Price, asMatch = price + Price(IsMatch + (st << 4) + ps, 1), asRep = asMatch + Price(IsRep + st, 1);
                        if (longest == MaxLen)                              // nothing can be better
                        {
                            furthest = Math.Max(furthest, i); int end = i + MaxLen;
                            for (int k = furthest + 1; k <= end; k++) nodes[k].Price = Infinity;
                            furthest = Math.Max(furthest, end); nodes[end].Price = Infinity;
                            int dist = foundDist[count - 1], back = dist == n.R0 ? 0 : dist == n.R1 ? 1 : dist == n.R2 ? 2 : dist == n.R3 ? 3 : dist + 4;
                            if (back > 0 && here > n.R0 && Same(here - n.R0 - 1, here, 0, MaxLen) == MaxLen) back = 0;
                            Reach(end, 0, i, back, MaxLen, 0);
                            for (int k = 1; k < MaxLen; k++) Find(here + k);
                            Arrive(ref nodes[end]); i = end;
                            break;
                        }

                        Reach(i + 1, price + Price(IsMatch + (st << 4) + ps, 0) + LiteralPrice(here, st, n.R0), i, -1, 1, 0);
                        if (here > n.R0 && d[here] == d[here - n.R0 - 1])
                            Reach(i + 1, asRep + Price(IsRepG0 + st, 0) + Price(IsRep0Long + (st << 4) + ps, 0), i, 0, 1, 0);
                        if (here > n.R0) TryTail(here, i, price, st, n.R0, -1, 0);
                        for (int k = 0; k < 4 && rest >= 2; k++)
                        {
                            int rep = k == 0 ? n.R0 : k == 1 ? n.R1 : k == 2 ? n.R2 : n.R3;
                            if (rep >= here) continue;
                            int len = Same(here - rep - 1, here, 0, rest);
                            if (len < 2) continue;
                            int cost = asRep + RepPrice(k, st, ps);
                            for (int l = len; l >= 2; l--) Reach(i + l, cost + lenPrice[1, ps, l], i, k, l, 0);
                            TryTail(here, i, cost + lenPrice[1, ps, len], st < 7 ? 8 : 11, rep, k, len);
                        }
                        int normal = asMatch + Price(IsRep + st, 0);
                        for (int k = 0, l = 2; k < count; k++)
                        {
                            int dist = foundDist[k];
                            for (; l <= foundLen[k]; l++) Reach(i + l, normal + lenPrice[0, ps, l] + DistPrice(dist, l), i, dist + 4, l, 0);
                            l = foundLen[k];
                            TryTail(here, i, normal + lenPrice[0, ps, l] + DistPrice(dist, l), st < 7 ? 7 : 10, dist, dist + 4, l);
                            l++;
                        }
                    }

                    var steps = new Stack<int>();
                    for (int k = i; k > 0; k = nodes[k].From) steps.Push(k);
                    foreach (int k in steps)
                    {
                        ref Node n = ref nodes[k];
                        int at = pos + n.From;
                        if (n.Tail == 0 || n.Back >= 0) { Write(at, n.Back, n.Length); at += n.Length; }
                        if (n.Tail > 0) { Write(at, -1, 1); Write(at + 1, 0, n.Tail); }
                    }
                    pos += i;
                }
                for (int k = 0; k < 5; k++) Shift();
                return [(byte)((pb * 5 + lp) * 9 + lc), .. o.ToArray()];
            }

            private void Write(int pos, int back, int len)
            {
                int ps = pos & pbMask;
                Bit(IsMatch + (state << 4) + ps, back < 0 ? 0 : 1);
                if (back < 0)
                {
                    int at = LiteralAt(pos), value = d[pos], m = 1, bits = 8;
                    if (state >= 7)
                        for (int match = d[pos - r0 - 1]; bits > 0;)
                        {
                            int mb = match >> --bits & 1, b = value >> bits & 1;
                            Bit(at + (1 + mb << 8) + m, b); m = m << 1 | b;
                            if (mb != b) break;
                        }
                    while (bits > 0) { int b = value >> --bits & 1; Bit(at + m, b); m = m << 1 | b; }
                    state = AfterLiteral(state);
                    return;
                }
                Bit(IsRep + state, back < 4 ? 1 : 0);
                if (back < 4)
                {
                    Bit(IsRepG0 + state, back == 0 ? 0 : 1);
                    if (back == 0)
                    {
                        Bit(IsRep0Long + (state << 4) + ps, len == 1 ? 0 : 1);
                        if (len == 1) { state = state < 7 ? 9 : 11; return; }
                    }
                    else
                    {
                        Bit(IsRepG1 + state, back == 1 ? 0 : 1);
                        if (back > 1) Bit(IsRepG2 + state, back - 2);
                        (r0, r1, r2, r3) = back == 1 ? (r1, r0, r2, r3) : back == 2 ? (r2, r0, r1, r3) : (r3, r0, r1, r2);
                    }
                    Length(RepLen, ps, len - 2);
                    state = state < 7 ? 8 : 11;
                    return;
                }
                Length(Len, ps, len - 2);
                int dist = back - 4, s = Slot(dist);
                Tree(Slots + Math.Min(len - 2, 3) * 64, 6, s);
                if (s >= 4)
                {
                    int bits = (s >> 1) - 1, first = (2 | s & 1) << bits;
                    if (s < 14) Reverse(Special + first - s, bits, dist - first);
                    else { Direct(dist - first >> 4, bits - 4); Reverse(Align, 4, dist & 15); }
                }
                (r0, r1, r2, r3) = (dist, r0, r1, r2);
                state = state < 7 ? 7 : 10;
            }

            private void Length(int at, int ps, int l)
            {
                Bit(at, l < 8 ? 0 : 1);
                if (l < 8) { Tree(at + 2 + ps * 8, 3, l); return; }
                Bit(at + 1, l < 16 ? 0 : 1);
                if (l < 16) Tree(at + 130 + ps * 8, 3, l - 8); else Tree(at + 258, 8, l - 16);
            }
        }

        private static ushort[] NewProbabilities(int bits)
        {
            var p = new ushort[Literal + (768 << bits)];
            Array.Fill(p, (ushort)1024);
            return p;
        }

        public static byte[] Decompress(ReadOnlySpan<byte> f, int size)
        {
            if (f.Length < 6 || f[0] >= 225) return null;
            int lc = f[0] % 9, lp = f[0] / 9 % 5, pb = f[0] / 45, at = 6, pos = 0, state = 0;
            if (lc + lp > 2) return null;
            var p = NewProbabilities(lc + lp);
            var o = new byte[size];
            uint range = 0xFFFFFFFF, code = (uint)(f[2] << 24 | f[3] << 16 | f[4] << 8 | f[5]), r0 = 0, r1 = 0, r2 = 0, r3 = 0;
            while (pos < size)
            {
                if (at > f.Length) return null;
                int ps = pos & (1 << pb) - 1, len;
                if (Bit(f, IsMatch + (state << 4) + ps) == 0)
                {
                    int lit = Literal + 768 * (((pos & (1 << lp) - 1) << lc) + ((pos == 0 ? 0 : o[pos - 1]) >> 8 - lc)), m = 1;
                    if (state >= 7)
                        for (int match = o[pos - (int)r0 - 1]; m < 256;)
                        {
                            int mb = (match <<= 1) >> 8 & 1, b = Bit(f, lit + (1 + mb << 8) + m);
                            m = m << 1 | b;
                            if (mb != b) break;
                        }
                    while (m < 256) m = m << 1 | Bit(f, lit + m);
                    o[pos++] = (byte)m;
                    state = AfterLiteral(state);
                    continue;
                }
                if (Bit(f, IsRep + state) != 0)
                {
                    if (Bit(f, IsRepG0 + state) == 0)
                    {
                        if (Bit(f, IsRep0Long + (state << 4) + ps) == 0)
                        {
                            if (r0 >= pos) return null;
                            o[pos] = o[pos - (int)r0 - 1]; pos++;
                            state = state < 7 ? 9 : 11;
                            continue;
                        }
                    }
                    else if (Bit(f, IsRepG1 + state) == 0) (r0, r1) = (r1, r0);
                    else if (Bit(f, IsRepG2 + state) == 0) (r0, r1, r2) = (r2, r0, r1);
                    else (r0, r1, r2, r3) = (r3, r0, r1, r2);
                    len = Length(f, RepLen, ps);
                    state = state < 7 ? 8 : 11;
                }
                else
                {
                    len = Length(f, Len, ps);
                    state = state < 7 ? 7 : 10;
                    uint s = (uint)Tree(f, Slots + Math.Min(len - 2, 3) * 64, 6), dist = s;
                    if (s >= 4)
                    {
                        int bits = (int)(s >> 1) - 1, table = Align;
                        dist = (2 | s & 1) << bits;
                        if (s < 14) table = Special + (int)(dist - s);
                        else
                        {
                            for (int k = bits - 1; k >= 4; k--)
                            {
                                Normalize(f); range >>= 1;
                                if (code >= range) { code -= range; dist += 1u << k; }
                            }
                            bits = 4;
                        }
                        for (int k = 0, m = 1; k < bits; k++) { int b = Bit(f, table + m); m = m << 1 | b; dist += (uint)b << k; }
                    }
                    (r0, r1, r2, r3) = (dist, r0, r1, r2);
                }
                if (r0 >= pos || len > size - pos) return null;
                for (; len > 0; len--, pos++) o[pos] = o[pos - (int)r0 - 1];
            }
            Normalize(f);
            return at == f.Length && code == 0 ? o : null;

            void Normalize(ReadOnlySpan<byte> f)
            {
                if (range >= 1 << 24) return;
                range <<= 8; code = code << 8 | (at < f.Length ? f[at] : 0u); at++;
            }
            int Bit(ReadOnlySpan<byte> f, int i)
            {
                Normalize(f);
                uint bound = (range >> 11) * p[i];
                if (code < bound) { range = bound; p[i] += (ushort)(2048 - p[i] >> 5); return 0; }
                range -= bound; code -= bound; p[i] -= (ushort)(p[i] >> 5);
                return 1;
            }
            int Tree(ReadOnlySpan<byte> f, int t, int bits)
            {
                int m = 1;
                for (int k = 0; k < bits; k++) m = m << 1 | Bit(f, t + m);
                return m - (1 << bits);
            }
            int Length(ReadOnlySpan<byte> f, int t, int ps) => 2 + (Bit(f, t) == 0 ? Tree(f, t + 2 + ps * 8, 3)
                : Bit(f, t + 1) == 0 ? 8 + Tree(f, t + 130 + ps * 8, 3) : 16 + Tree(f, t + 258, 8));
        }
    }
}
