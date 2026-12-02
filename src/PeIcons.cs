using System;
using System.Collections.Generic;
using System.IO;

namespace DragLaunch
{
    /// <summary>
    /// Liest Icon-Gruppen direkt aus einer Programmdatei (.exe, .dll, .scr …) und baut daraus eine .ico im Speicher.
    /// Rückfall, wenn Windows (PrivateExtractIcons) scheitert, z. B. wenn die Icons die Ressourcen-Nummer 0 tragen
    /// (kommt bei mit py2exe u. ä. gebauten Programmen vor) – Windows hält 0 für "keine Angabe" und findet sie nicht.
    /// </summary>
    public static class PeIcons
    {
        private const int RT_ICON = 3, RT_GROUP_ICON = 14;

        /// <summary>
        /// .ico-Bytes der Icon-Gruppe: index &gt;= 0 = n-te Gruppe (wie bei Windows), index &lt; 0 = Gruppe mit Ressourcen-ID -index.
        /// null, wenn die Datei keine lesbaren Icons hat.
        /// </summary>
        public static byte[] ExtractIco(string file, int index)
        {
            try
            {
                byte[] d = File.ReadAllBytes(file);
                var res = ReadResources(d);
                if (res == null || !res.TryGetValue(RT_GROUP_ICON, out var groups) || groups.Count == 0) return null;
                res.TryGetValue(RT_ICON, out var icons);
                if (icons == null) return null;

                byte[] grp = null;
                if (index >= 0) { if (index < groups.Count) grp = groups[index].Data; }
                else foreach (var g in groups) if (g.Id == -index) { grp = g.Data; break; }
                if (grp == null || grp.Length < 6) return null;

                int count = BitConverter.ToUInt16(grp, 4);
                var parts = new List<(byte[] hdr, byte[] img)>();
                for (int i = 0; i < count; i++)
                {
                    int e = 6 + 14 * i;
                    if (e + 14 > grp.Length) break;
                    int id = BitConverter.ToUInt16(grp, e + 12);
                    byte[] img = null;
                    foreach (var ic in icons) if (ic.Id == id) { img = ic.Data; break; }
                    if (img == null) continue;
                    var hdr = new byte[16];
                    Buffer.BlockCopy(grp, e, hdr, 0, 8);                       // Breite, Höhe, Farben, reserviert, Ebenen, Bits
                    BitConverter.GetBytes(img.Length).CopyTo(hdr, 8);
                    parts.Add((hdr, img));
                }
                if (parts.Count == 0) return null;

                using var ms = new MemoryStream();
                ms.Write(new byte[] { 0, 0, 1, 0 }, 0, 4);
                ms.Write(BitConverter.GetBytes((ushort)parts.Count), 0, 2);
                int offset = 6 + 16 * parts.Count;
                foreach (var (hdr, img) in parts)
                {
                    BitConverter.GetBytes(offset).CopyTo(hdr, 12);
                    ms.Write(hdr, 0, 16);
                    offset += img.Length;
                }
                foreach (var (_, img) in parts) ms.Write(img, 0, img.Length);
                return ms.ToArray();
            }
            catch (Exception ex)
            {
                Log.Note("Icons aus " + Path.GetFileName(file) + " nicht lesbar: " + ex.Message);
                return null;
            }
        }

        private class Res { public int Id; public byte[] Data; }

        /// <summary>Ressourcen-Typ -> Einträge (in Dateireihenfolge, benannte zuerst wie bei Windows).</summary>
        private static Dictionary<int, List<Res>> ReadResources(byte[] d)
        {
            if (d.Length < 0x40 || d[0] != 'M' || d[1] != 'Z') return null;
            int pe = BitConverter.ToInt32(d, 0x3C);
            if (pe <= 0 || pe + 24 > d.Length || BitConverter.ToUInt32(d, pe) != 0x00004550) return null;   // "PE\0\0"
            int nsec = BitConverter.ToUInt16(d, pe + 6);
            int optSize = BitConverter.ToUInt16(d, pe + 20);
            int opt = pe + 24;
            int magic = BitConverter.ToUInt16(d, opt);
            int dataDirs = opt + (magic == 0x20B ? 112 : 96);
            uint rsrcRva = BitConverter.ToUInt32(d, dataDirs + 2 * 8);
            if (rsrcRva == 0) return null;

            var secs = new List<(uint va, uint vsize, uint raw, uint rawSize)>();
            int so = opt + optSize;
            for (int i = 0; i < nsec; i++)
            {
                int s = so + i * 40;
                if (s + 40 > d.Length) break;
                secs.Add((BitConverter.ToUInt32(d, s + 12), BitConverter.ToUInt32(d, s + 8),
                          BitConverter.ToUInt32(d, s + 20), BitConverter.ToUInt32(d, s + 16)));
            }
            long ToOffset(uint rva)
            {
                foreach (var (va, vsize, raw, rawSize) in secs)
                    if (rva >= va && rva < va + Math.Max(vsize, rawSize)) return rva - va + raw;
                return -1;
            }
            long baseOff = ToOffset(rsrcRva);
            if (baseOff < 0) return null;

            List<(uint name, uint ptr)> Dir(long off)
            {
                var list = new List<(uint, uint)>();
                long p = baseOff + off;
                if (p + 16 > d.Length) return list;
                int n = BitConverter.ToUInt16(d, (int)p + 12) + BitConverter.ToUInt16(d, (int)p + 14);
                for (int i = 0; i < n && i < 4096; i++)
                {
                    long e = p + 16 + i * 8;
                    if (e + 8 > d.Length) break;
                    list.Add((BitConverter.ToUInt32(d, (int)e), BitConverter.ToUInt32(d, (int)e + 4)));
                }
                return list;
            }

            var result = new Dictionary<int, List<Res>>();
            foreach (var (type, tptr) in Dir(0))
            {
                if ((type & 0x80000000) != 0 || (tptr & 0x80000000) == 0) continue;
                if (type != RT_ICON && type != RT_GROUP_ICON) continue;
                var list = new List<Res>();
                foreach (var (name, nptr) in Dir(tptr & 0x7FFFFFFF))
                {
                    if ((nptr & 0x80000000) == 0) continue;
                    var langs = Dir(nptr & 0x7FFFFFFF);
                    if (langs.Count == 0) continue;
                    long entry = baseOff + (langs[0].ptr & 0x7FFFFFFF);
                    if (entry + 8 > d.Length) continue;
                    long off = ToOffset(BitConverter.ToUInt32(d, (int)entry));
                    int size = BitConverter.ToInt32(d, (int)entry + 4);
                    if (off < 0 || size <= 0 || off + size > d.Length) continue;
                    var data = new byte[size];
                    Buffer.BlockCopy(d, (int)off, data, 0, size);
                    list.Add(new Res { Id = (name & 0x80000000) != 0 ? -1 : (int)name, Data = data });
                }
                result[(int)type] = list;
            }
            return result;
        }
    }
}
