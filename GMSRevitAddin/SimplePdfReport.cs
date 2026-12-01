using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace GMSRevitAddin
{
    /// <summary>
    /// Minimal, dependency-free text-report PDF writer (same "no NuGet for one file format" reasoning
    /// as StockLengthOptimizer's XlsxWriter). Lays out headings, wrapped paragraphs, and rules on US
    /// Letter pages with a "Page X of Y" footer, keeping headings with the start of their content
    /// across page breaks.
    ///
    /// Uses the PDF standard Type 1 fonts Helvetica / Helvetica-Bold (built into every viewer, so
    /// nothing is embedded) with WinAnsiEncoding. Line wrapping measures text with Helvetica's
    /// published AFM widths (Arial is metric-compatible). Characters outside Windows-1252 are written
    /// as '?', except a few common lookalikes (′ ″ − etc.) that are mapped to their ASCII forms.
    /// </summary>
    internal sealed class SimplePdfReport
    {
        // US Letter, 0.75" margins, in PDF points (1/72").
        private const float PageWidth = 612f, PageHeight = 792f, Margin = 54f;
        private const float FooterSize = 8f;
        private const float LineSpacing = 1.25f;

        private readonly string _footerLeft;
        private readonly List<Block> _blocks = new List<Block>();

        private sealed class Block
        {
            public List<string> Units;   // unbreakable pieces, joined by a single space when wrapping
            public float Size, Indent, SpaceBefore, Gray;
            public bool Bold, KeepWithNext, IsRule;
            public List<string> Lines;   // filled in by layout
            public float LineHeight => Size * LineSpacing;
        }

        /// <param name="footerLeft">Text printed bottom-left on every page (e.g. report + project name).</param>
        public SimplePdfReport(string footerLeft)
        {
            _footerLeft = footerLeft ?? string.Empty;
        }

        /// <summary>Adds text that wraps at word boundaries.</summary>
        /// <param name="gray">0 = black … 1 = white.</param>
        /// <param name="keepWithNext">Never leave this block alone at the bottom of a page — move it to
        /// the next page with the start of the following block (use for headings).</param>
        public void AddText(string text, float size, bool bold = false, float indent = 0, float spaceBefore = 0,
                            float gray = 0, bool keepWithNext = false)
        {
            var words = (text ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            AddUnits(words, size, bold, indent, spaceBefore, gray, keepWithNext);
        }

        /// <summary>Adds a paragraph built from unbreakable pieces (e.g. "Sheet Name,"): a line only
        /// breaks between pieces, unless one piece alone is wider than the line.</summary>
        public void AddUnits(IEnumerable<string> units, float size, bool bold = false, float indent = 0,
                             float spaceBefore = 0, float gray = 0, bool keepWithNext = false)
        {
            _blocks.Add(new Block
            {
                Units = units.Where(u => !string.IsNullOrEmpty(u)).ToList(),
                Size = size, Bold = bold, Indent = indent, SpaceBefore = spaceBefore,
                Gray = gray, KeepWithNext = keepWithNext
            });
        }

        /// <summary>Adds a thin full-width horizontal line.</summary>
        public void AddRule(float spaceBefore = 4)
        {
            _blocks.Add(new Block { IsRule = true, Size = 4, SpaceBefore = spaceBefore, Units = new List<string>() });
        }

        /// <summary>Lays out and writes the PDF.</summary>
        public void Save(string path)
        {
            File.WriteAllBytes(path, Build());
        }

        // ── Layout ───────────────────────────────────────────────────────────────────────────────────

        private byte[] Build()
        {
            float contentWidth = PageWidth - 2 * Margin;
            foreach (Block b in _blocks)
                b.Lines = b.IsRule ? new List<string> { string.Empty } : Wrap(b.Units, contentWidth - b.Indent, b.Size, b.Bold);

            float top = PageHeight - Margin;
            float bottom = Margin + FooterSize * 2.5f; // leave room for the footer
            var pages = new List<StringBuilder> { new StringBuilder() };
            float y = top;

            for (int i = 0; i < _blocks.Count; i++)
            {
                Block b = _blocks[i];
                bool atTop = y >= top;
                float spaceBefore = atTop ? 0 : b.SpaceBefore;

                // Headings: make sure the heading and the start of what follows fit together.
                if (!atTop && y - spaceBefore - NeededForChain(i) < bottom)
                {
                    pages.Add(new StringBuilder());
                    y = top;
                    spaceBefore = 0;
                }
                y -= spaceBefore;

                if (b.IsRule)
                {
                    y -= b.LineHeight / 2;
                    pages[pages.Count - 1].AppendFormat(CultureInfo.InvariantCulture,
                        "0.75 G 0.5 w {0:0.##} {1:0.##} m {2:0.##} {1:0.##} l S\n", Margin, y, PageWidth - Margin);
                    y -= b.LineHeight / 2;
                    continue;
                }

                foreach (string line in b.Lines)
                {
                    if (y - b.LineHeight < bottom)
                    {
                        pages.Add(new StringBuilder());
                        y = top;
                    }
                    y -= b.LineHeight;
                    float baseline = y + (b.LineHeight - b.Size) / 2 + b.Size * 0.22f;
                    AppendText(pages[pages.Count - 1], line, Margin + b.Indent, baseline, b.Size, b.Bold, b.Gray);
                }
            }

            // Footers, now that the page count is known.
            for (int p = 0; p < pages.Count; p++)
            {
                float fy = Margin;
                AppendText(pages[p], _footerLeft, Margin, fy, FooterSize, false, 0.45f);
                string right = "Page " + (p + 1) + " of " + pages.Count;
                AppendText(pages[p], right, PageWidth - Margin - TextWidth(right, FooterSize, false), fy, FooterSize, false, 0.45f);
            }

            return WritePdf(pages);
        }

        /// <summary>Vertical space needed to place block <paramref name="i"/> without stranding it:
        /// for a keep-with-next chain, every chained block's first line(s) plus the first two lines of
        /// the block that ends the chain.</summary>
        private float NeededForChain(int i)
        {
            float needed = 0;
            for (int j = i; j < _blocks.Count; j++)
            {
                Block b = _blocks[j];
                bool last = !b.KeepWithNext || j == _blocks.Count - 1;
                int lines = Math.Min(b.Lines.Count, last ? 2 : b.Lines.Count);
                needed += (j == i ? 0 : b.SpaceBefore) + b.LineHeight * Math.Max(1, lines);
                if (last) break;
            }
            return needed;
        }

        private static List<string> Wrap(List<string> units, float width, float size, bool bold)
        {
            var lines = new List<string>();
            var current = new StringBuilder();
            float currentWidth = 0, space = TextWidth(" ", size, bold);

            foreach (string unit in units)
            {
                float w = TextWidth(unit, size, bold);
                if (current.Length > 0 && currentWidth + space + w > width)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    currentWidth = 0;
                }

                if (current.Length == 0 && w > width)
                {
                    // A single piece wider than the line: fall back to breaking it at its own spaces,
                    // then hard-breaking any word that still doesn't fit.
                    foreach (string piece in BreakLong(unit, width, size, bold))
                    {
                        if (current.Length > 0) { lines.Add(current.ToString()); current.Clear(); }
                        current.Append(piece);
                    }
                    currentWidth = TextWidth(current.ToString(), size, bold);
                    continue;
                }

                if (current.Length > 0) { current.Append(' '); currentWidth += space; }
                current.Append(unit);
                currentWidth += w;
            }
            if (current.Length > 0 || lines.Count == 0)
                lines.Add(current.ToString());
            return lines;
        }

        private static IEnumerable<string> BreakLong(string text, float width, float size, bool bold)
        {
            var line = new StringBuilder();
            foreach (char c in text)
            {
                if (line.Length > 0 && TextWidth(line.ToString() + c, size, bold) > width)
                {
                    yield return line.ToString();
                    line.Clear();
                }
                line.Append(c);
            }
            if (line.Length > 0)
                yield return line.ToString();
        }

        // ── PDF output ───────────────────────────────────────────────────────────────────────────────

        private static void AppendText(StringBuilder sb, string text, float x, float y, float size, bool bold, float gray)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "BT /{0} {1:0.##} Tf {2:0.###} g {3:0.##} {4:0.##} Td (",
                bold ? "F2" : "F1", size, gray, x, y);
            foreach (byte b in ToWinAnsi(text))
            {
                if (b == '\\' || b == '(' || b == ')') sb.Append('\\').Append((char)b);
                else if (b < 32 || b > 126) sb.Append('\\').Append(Convert.ToString(b, 8).PadLeft(3, '0'));
                else sb.Append((char)b);
            }
            sb.Append(") Tj ET\n");
        }

        private static byte[] WritePdf(List<StringBuilder> pages)
        {
            // Object numbers: 1 catalog, 2 pages, 3 Helvetica, 4 Helvetica-Bold, then (page, content) pairs.
            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                null, // pages tree, filled in below
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>"
            };
            var kids = new List<string>();
            foreach (StringBuilder content in pages)
            {
                int pageObj = objects.Count + 1, contentObj = objects.Count + 2;
                kids.Add(pageObj + " 0 R");
                objects.Add(string.Format(CultureInfo.InvariantCulture,
                    "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {0} {1}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {2} 0 R >>",
                    PageWidth, PageHeight, contentObj));
                string stream = content.ToString();
                objects.Add("<< /Length " + Encoding.ASCII.GetByteCount(stream) + " >>\nstream\n" + stream + "endstream");
            }
            objects[1] = "<< /Type /Pages /Kids [" + string.Join(" ", kids) + "] /Count " + pages.Count + " >>";

            // Every byte written is ASCII (non-ASCII text is octal-escaped above), so offsets = char counts.
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int>();
            for (int i = 0; i < objects.Count; i++)
            {
                offsets.Add(pdf.Length);
                pdf.Append(i + 1).Append(" 0 obj\n").Append(objects[i]).Append("\nendobj\n");
            }
            int xref = pdf.Length;
            pdf.Append("xref\n0 ").Append(objects.Count + 1).Append("\n0000000000 65535 f \n");
            foreach (int off in offsets)
                pdf.Append(off.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
            pdf.Append("trailer\n<< /Size ").Append(objects.Count + 1).Append(" /Root 1 0 R >>\nstartxref\n")
               .Append(xref).Append("\n%%EOF\n");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        // ── Encoding + metrics ───────────────────────────────────────────────────────────────────────

        // Windows-1252's 0x80–0x9F block (the only range where it differs from Latin-1).
        private static readonly Dictionary<char, byte> Cp1252High = new Dictionary<char, byte>
        {
            ['€'] = 0x80, ['‚'] = 0x82, ['ƒ'] = 0x83, ['„'] = 0x84, ['…'] = 0x85, ['†'] = 0x86, ['‡'] = 0x87,
            ['ˆ'] = 0x88, ['‰'] = 0x89, ['Š'] = 0x8A, ['‹'] = 0x8B, ['Œ'] = 0x8C, ['Ž'] = 0x8E, ['‘'] = 0x91,
            ['’'] = 0x92, ['“'] = 0x93, ['”'] = 0x94, ['•'] = 0x95, ['–'] = 0x96, ['—'] = 0x97, ['˜'] = 0x98,
            ['™'] = 0x99, ['š'] = 0x9A, ['›'] = 0x9B, ['œ'] = 0x9C, ['ž'] = 0x9E, ['Ÿ'] = 0x9F,
            // Lookalikes common in fastener/dimension names that Windows-1252 lacks.
            ['′'] = (byte)'\'', ['″'] = (byte)'"', ['−'] = (byte)'-', ['‐'] = (byte)'-', ['‑'] = (byte)'-',
            [' '] = (byte)' '
        };

        private static byte[] ToWinAnsi(string text)
        {
            var bytes = new byte[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                byte b;
                if (Cp1252High.TryGetValue(c, out b)) bytes[i] = b;
                else if ((c >= 32 && c <= 126) || (c >= 160 && c <= 255)) bytes[i] = (byte)c;
                else bytes[i] = (byte)'?';
            }
            return bytes;
        }

        // Helvetica / Helvetica-Bold advance widths (1/1000 em) for ASCII 32..126, from the Adobe AFMs.
        private static readonly short[] HelveticaWidths =
        {
            278,278,355,556,556,889,667,191,333,333,389,584,278,333,278,278,
            556,556,556,556,556,556,556,556,556,556,278,278,584,584,584,556,
            1015,667,667,722,722,667,611,778,722,278,500,667,556,833,722,778,
            667,778,722,667,611,722,667,944,667,667,611,278,278,278,469,556,
            333,556,556,500,556,556,278,556,556,222,222,500,222,833,556,556,
            556,556,333,500,278,556,500,722,500,500,500,334,260,334,584
        };
        private static readonly short[] HelveticaBoldWidths =
        {
            278,333,474,556,556,889,722,238,333,333,389,584,278,333,278,278,
            556,556,556,556,556,556,556,556,556,556,333,333,584,584,584,611,
            975,722,722,722,722,667,611,778,722,278,556,722,611,833,722,778,
            667,778,722,667,611,722,667,944,667,667,611,333,278,333,584,556,
            333,556,611,556,611,556,333,611,611,278,278,556,278,889,611,611,
            611,611,389,556,333,611,556,778,556,556,500,389,280,389,584
        };

        private static float TextWidth(string text, float size, bool bold)
        {
            short[] table = bold ? HelveticaBoldWidths : HelveticaWidths;
            int units = 0;
            foreach (byte b in ToWinAnsi(text ?? string.Empty))
            {
                if (b >= 32 && b <= 126) units += table[b - 32];
                else if (b == 0x97) units += 1000;               // em dash
                else if (b == 0x91 || b == 0x92) units += bold ? 278 : 222; // single quotes
                else units += bold ? 611 : 556;                   // reasonable default for the rest
            }
            return units * size / 1000f;
        }
    }
}
