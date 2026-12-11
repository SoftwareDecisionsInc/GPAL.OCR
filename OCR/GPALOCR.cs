// =============================================================================
// GPAL - Generally Positive Automation Library
// Copyright © 2026 Software Decisions, Inc. All rights reserved.
//
// This file is part of GPAL.
// Licensed under the Apache License, Version 2.0
//
// Primary development, architecture, and vision by Michael B. Vederman,
// CEO of Software Decisions, Inc., Texas.
//
// Internal development maintained privately.
// Public releases appear on GitHub: https://github.com/SoftwareDecisionsInc/GPAL.
//
// See LICENSE for full terms.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Tesseract;
using static GenerallyPositive.Enums;

namespace GenerallyPositive.OCR
{
    /// <summary>
    /// Text reading for GPAL, with Tesseract. GPAL reads text through whatever reader is registered with it and
    /// carries none of its own, so a workflow that reads text adds this package and registers it once at startup.
    /// </summary>
    /// <example>
    /// <code>
    /// GPALOCR.Register();
    ///
    /// string text = null;
    /// GPAL.OCR
    ///     .WithInput((GPALFile)@"C:\scans\letter.png")
    ///     .SaveTo(ref text);
    /// </code>
    /// </example>
    public static class GPALOCR
    {
        /// <summary>
        /// Hands GPAL the Tesseract reader, so GPAL.OCR can read. Call it once, before the first GPAL.OCR.
        /// </summary>
        public static void Register()
        {
            GPAL.RegisterOCRReader(new TesseractReader());
        }
    }

    /// <summary>
    /// Reads text with Tesseract. Each try cleans the picture further before reading it: grayscale and scaled to
    /// the DPI asked for, then black and white, then straightened, then black and white by a method suited to
    /// uneven scans, and larger.
    /// </summary>
    internal sealed class TesseractReader : IOCRReader
    {
        // the trained data the Tesseract.Data packages put beside the program
        private static readonly string TessData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

        // a picture is scaled by no less and no more than this, so a wrong resolution cannot make it unreadable
        private const float MIN_SCALE = 0.25f;
        private const float MAX_SCALE = 4f;

        // the last tries read the picture this much larger again, for small print
        private const float LARGER = 1.5f;

        public string LanguageFile(OCRLanguage language)
        {
            return Path.Combine(TessData, CodeOf(language) + ".traineddata");
        }

        public OCRResult ReadImage(Bitmap image, OCRReadSettings settings)
        {
            OCRResult retVal = new OCRResult();
            byte[] png;

            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                png = stream.ToArray();
            }

            using (Pix source = Pix.LoadFromMemory(png))
            using (Pix ready = PrepareImage(source, settings))
            using (Pix unruled = true == settings.Table ? WithoutLines(ready) : ready.Clone())
            using (TesseractEngine engine = new TesseractEngine(TessData, CodeOf(settings.Language), (Tesseract.EngineMode)(int)settings.EngineMode))
            {
                if (false == string.IsNullOrEmpty(settings.Whitelist))
                    engine.SetVariable("tessedit_char_whitelist", settings.Whitelist);

                engine.SetVariable("user_defined_dpi", settings.DPI);

                // Tesseract's notes, such as how many diacritics it found, go nowhere rather than to the console
                engine.SetVariable("debug_file", "NUL");

                // a table is read as scattered text, every scrap Tesseract can find, since GPAL lays out the cells from
                // where the words are; reading it as a page, Tesseract guesses at blocks and garbles cells it groups
                // wrongly
                using (Page page = engine.Process(unruled, true == settings.Table ? PageSegMode.SparseText : PageSegMode.Auto))
                {
                    retVal.Confidence = page.GetMeanConfidence() * 100;

                    using (ResultIterator words = page.GetIterator())
                    {
                        words.Begin();

                        do
                        {
                            string text = words.GetText(PageIteratorLevel.Word)?.Trim();

                            if (false == string.IsNullOrEmpty(text) && true == words.TryGetBoundingBox(PageIteratorLevel.Word, out Rect box))
                                retVal.Words.Add(new OCRWord
                                {
                                    Text = text,
                                    Box = new RectangleF(box.X1, box.Y1, box.Width, box.Height),
                                    Confidence = words.GetConfidence(PageIteratorLevel.Word)
                                });
                        }
                        while (true == words.Next(PageIteratorLevel.Word));

                        words.Begin();

                        do
                        {
                            string text = words.GetText(PageIteratorLevel.TextLine)?.Trim();

                            if (false == string.IsNullOrEmpty(text))
                                retVal.Lines.Add(text);
                        }
                        while (true == words.Next(PageIteratorLevel.TextLine));
                    }

                    // the cleaned picture with its ruled lines, where the cells are found; the words were read from
                    // the same picture with the lines taken out, so their boxes match it
                    if (true == settings.Table)
                        retVal.Image = ToBitmap(ready);
                }
            }

            return retVal;
        }

        public List<List<OCRWord>> ReadCells(Bitmap image, List<Rectangle> cells, OCRReadSettings settings)
        {
            List<List<OCRWord>> retVal = new List<List<OCRWord>>();
            byte[] png;

            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                png = stream.ToArray();
            }

            // one start of Tesseract for every cell, each read as a region of the same picture; made black and white
            // when the try asks for it, but never straightened or scaled, which would move the cells
            using (Pix source = Pix.LoadFromMemory(png))
            using (Pix ready = 0 < settings.Attempt ? PrepareImage(source, new OCRReadSettings { DPI = settings.DPI, SourceDPI = settings.DPI, Attempt = 1 }) : source.Clone())
            using (TesseractEngine engine = new TesseractEngine(TessData, CodeOf(settings.Language), (Tesseract.EngineMode)(int)settings.EngineMode))
            {
                if (false == string.IsNullOrEmpty(settings.Whitelist))
                    engine.SetVariable("tessedit_char_whitelist", settings.Whitelist);

                engine.SetVariable("user_defined_dpi", settings.DPI);
                engine.SetVariable("debug_file", "NUL");

                foreach (Rectangle cell in cells)
                {
                    List<OCRWord> words = new List<OCRWord>();

                    using (Page page = engine.Process(ready, new Rect(cell.X, cell.Y, cell.Width, cell.Height), PageSegMode.SingleLine))
                    using (ResultIterator iterator = page.GetIterator())
                    {
                        iterator.Begin();

                        do
                        {
                            string text = iterator.GetText(PageIteratorLevel.Word)?.Trim();

                            if (false == string.IsNullOrEmpty(text) && true == iterator.TryGetBoundingBox(PageIteratorLevel.Word, out Rect box))
                                words.Add(new OCRWord
                                {
                                    Text = text,
                                    Box = new RectangleF(box.X1, box.Y1, box.Width, box.Height),
                                    Confidence = iterator.GetConfidence(PageIteratorLevel.Word)
                                });
                        }
                        while (true == iterator.Next(PageIteratorLevel.Word));
                    }

                    retVal.Add(words);
                }
            }

            return retVal;
        }

        /// <summary>
        /// The picture cleaned for the try: try 0 grayscale and scaled to the DPI, 1 also black and white, 2 also
        /// straightened, 3 and on black and white by Sauvola's method, which copes with uneven light, straightened
        /// and larger.
        /// </summary>
        private static Pix PrepareImage(Pix source, OCRReadSettings settings)
        {
            float scale = Math.Max(MIN_SCALE, Math.Min(MAX_SCALE, (float)settings.DPI / Math.Max(1, settings.SourceDPI) * (3 <= settings.Attempt ? LARGER : 1f)));
            Pix retVal = 32 == source.Depth ? source.ConvertRGBToGray() : source.Clone();

            if (0.05f < Math.Abs(scale - 1f))
                retVal = ReplacePix(retVal, retVal.Scale(scale, scale));

            if (3 <= settings.Attempt)
                retVal = ReplacePix(retVal, retVal.BinarizeSauvola(10, 0.35f, true));
            else if (1 <= settings.Attempt)
                retVal = ReplacePix(retVal, retVal.BinarizeOtsuAdaptiveThreshold(200, 200, 10, 10, 0.1f));

            if (2 <= settings.Attempt)
                retVal = ReplacePix(retVal, retVal.Deskew());

            retVal.XRes = settings.DPI;
            retVal.YRes = settings.DPI;

            return retVal;
        }

        /// <summary>
        /// A form's picture with its ruled lines taken out, the lines across and, turned on its side, the lines
        /// down, since a line next to text is read as a 1, an l or a bar.
        /// </summary>
        private static Pix WithoutLines(Pix picture)
        {
            Pix retVal = 8 == picture.Depth ? picture.Clone() : picture.ConvertTo8(0);

            retVal = ReplacePix(retVal, retVal.RemoveLines());
            retVal = ReplacePix(retVal, retVal.Rotate90(1));
            retVal = ReplacePix(retVal, retVal.RemoveLines());
            retVal = ReplacePix(retVal, retVal.Rotate90(-1));

            return retVal;
        }

        /// <summary>
        /// Disposes a picture that a cleaning step has replaced, and hands back the new one.
        /// </summary>
        private static Pix ReplacePix(Pix old, Pix replacement)
        {
            old.Dispose();
            return replacement;
        }

        /// <summary>
        /// A cleaned picture as a gray Bitmap. Leptonica keeps pixels packed in 32-bit words, the first pixel in
        /// the highest bits: 32 one-bit pixels a word, 1 for black, or four 8-bit gray ones.
        /// </summary>
        private static Bitmap ToBitmap(Pix picture)
        {
            int width = picture.Width;
            int height = picture.Height;
            PixData data = picture.GetData();
            Bitmap retVal = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bits = retVal.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            byte[] row = new byte[bits.Stride];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    uint word = (uint)Marshal.ReadInt32(data.Data, (y * data.WordsPerLine + (1 == picture.Depth ? x / 32 : x / 4)) * 4);
                    byte gray = 1 == picture.Depth
                        ? (byte)(0 == ((word >> (31 - x % 32)) & 1) ? 255 : 0)
                        : (byte)(word >> (24 - 8 * (x % 4)));

                    row[x * 3] = gray;
                    row[x * 3 + 1] = gray;
                    row[x * 3 + 2] = gray;
                }

                Marshal.Copy(row, 0, bits.Scan0 + y * bits.Stride, bits.Stride);
            }

            retVal.UnlockBits(bits);
            retVal.SetResolution(picture.XRes, picture.YRes);

            return retVal;
        }

        /// <summary>
        /// Tesseract's code for a language, which names its trained data file.
        /// </summary>
        private static string CodeOf(OCRLanguage language)
        {
            string retVal;

            switch (language)
            {
                case OCRLanguage.Spanish:
                    retVal = "spa";
                    break;
                case OCRLanguage.French:
                    retVal = "fra";
                    break;
                case OCRLanguage.German:
                    retVal = "deu";
                    break;
                default:
                    retVal = "eng";
                    break;
            }

            return retVal;
        }
    }
}
