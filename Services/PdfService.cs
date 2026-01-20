using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using iText.Kernel.Pdf;
using iText.Kernel.Geom;
using iText.Kernel.Colors;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Pdf.Canvas;

namespace PdfTemplateManager.Services
{
    public class PdfService
    {
        // Extract variables starting with '#'
        public List<string> ExtractVariables(string filePath)
        {
            var variables = new HashSet<string>();
            try
            {
                using (var document = UglyToad.PdfPig.PdfDocument.Open(filePath))
                {
                    foreach (var page in document.GetPages())
                    {
                        var words = page.GetWords();
                        foreach (var word in words)
                        {
                            if (word.Text.StartsWith("#"))
                            {
                                // Clean up punctuation if attached (e.g. #nome, -> #nome)
                                // Only keep alphanumeric and underscores allowing extraction
                                var cleanVar = new string(word.Text.TakeWhile(c => char.IsLetterOrDigit(c) || c == '#' || c == '_').ToArray());
                                if (cleanVar.Length > 1) 
                                {
                                    variables.Add(cleanVar);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao ler PDF: {ex.Message}");
            }
            return variables.ToList();
        }

        // Replace variables with values
        public void ReplaceVariables(string inputPath, string outputPath, Dictionary<string, string> replacements)
        {
            var locations = GetVariableLocations(inputPath, replacements.Keys.ToList());

            using (var reader = new PdfReader(inputPath))
            using (var writer = new PdfWriter(outputPath))
            using (var pdfDoc = new iText.Kernel.Pdf.PdfDocument(reader, writer))
            {
                foreach (var loc in locations)
                {
                    try 
                    {
                        var page = pdfDoc.GetPage(loc.PageNumber);
                        var canvas = new PdfCanvas(page);
                        
                        // PdfPig coordinates (Bottom-Left origin) -> iText coordinates (usually same)
                        var rect = new Rectangle((float)loc.Rect.Left, (float)loc.Rect.Bottom, (float)loc.Rect.Width, (float)loc.Rect.Height);
                        
                        // 1. Erase old text
                        canvas.SaveState();
                        canvas.SetFillColor(ColorConstants.WHITE);
                        canvas.Rectangle(rect);
                        canvas.Fill();
                        canvas.RestoreState();

                        // 2. Prepare new text
                        if (replacements.TryGetValue(loc.Name, out string value))
                        {
                            // Visual Scaling Strategy: Match Font CapHeight to Box Height
                            string standardFont = StandardFonts.HELVETICA;
                            if (!string.IsNullOrEmpty(loc.FontName))
                            {
                                var lowerFont = loc.FontName.ToLower();
                                bool isBold = lowerFont.Contains("bold");
                                bool isItalic = lowerFont.Contains("italic") || lowerFont.Contains("oblique");

                                if (lowerFont.Contains("times") || lowerFont.Contains("serif"))
                                {
                                    if (isBold && isItalic) standardFont = StandardFonts.TIMES_BOLDITALIC;
                                    else if (isBold) standardFont = StandardFonts.TIMES_BOLD;
                                    else if (isItalic) standardFont = StandardFonts.TIMES_ITALIC;
                                    else standardFont = StandardFonts.TIMES_ROMAN;
                                }
                                else if (lowerFont.Contains("courier") || lowerFont.Contains("mono"))
                                {
                                    if (isBold && isItalic) standardFont = StandardFonts.COURIER_BOLDOBLIQUE;
                                    else if (isBold) standardFont = StandardFonts.COURIER_BOLD;
                                    else if (isItalic) standardFont = StandardFonts.COURIER_OBLIQUE;
                                    else standardFont = StandardFonts.COURIER;
                                }
                                else 
                                {
                                    if (isBold && isItalic) standardFont = StandardFonts.HELVETICA_BOLDOBLIQUE;
                                    else if (isBold) standardFont = StandardFonts.HELVETICA_BOLD;
                                    else if (isItalic) standardFont = StandardFonts.HELVETICA_OBLIQUE;
                                    else standardFont = StandardFonts.HELVETICA;
                                }
                            }
                            
                            PdfFont font = PdfFontFactory.CreateFont(standardFont);
                            
                            // Calculate target size based on Cap Height matching
                            // Get metric (usually out of 1000)
                            float capHeightEM = font.GetFontProgram().GetFontMetrics().GetCapHeight();
                            // If invalid/missing, default to 700 (typical for Helvetica/Times)
                            if (capHeightEM <= 0) capHeightEM = 700;

                            // Calculate target size
                            // Formula: TargetPixels = (FontSize * CapHeightEM) / 1000
                            // So: FontSize = (TargetPixels * 1000) / CapHeightEM
                            float boxHeight = (float)loc.Rect.Height;
                            float calculatedFontSize = (boxHeight * 1000f) / capHeightEM;
                            
                            // Safety clamp: Don't let it simply vanish or explode if box is weird
                            if (calculatedFontSize < 4) calculatedFontSize = 4;
                            if (calculatedFontSize > 72) calculatedFontSize = 72;

                            Console.WriteLine($"[DEBUG] {loc.Name}: BoxHeight={boxHeight:F2}, CapMetric={capHeightEM} -> CalculatedSize={calculatedFontSize:F2}");

                            // 3. Draw
                             canvas.BeginText();
                             canvas.SetFontAndSize(font, calculatedFontSize);
                             
                             // Align bottom
                             canvas.MoveText((float)loc.Rect.Left, (float)loc.Rect.Bottom); 
                             canvas.ShowText(value);
                             canvas.EndText();
                        }
                    }
                    catch (Exception ex)
                    {
                         Console.WriteLine($"Erro ao substituir {loc.Name}: {ex.Message}");
                    }
                }
            }
        }

        private List<VariableLocation> GetVariableLocations(string inputPath, List<string> targetVars)
        {
            var locs = new List<VariableLocation>();
            using (var document = UglyToad.PdfPig.PdfDocument.Open(inputPath))
            {
                foreach (var page in document.GetPages())
                {
                    foreach (var word in page.GetWords())
                    {
                        var text = word.Text;
                         var cleanText = new string(text.TakeWhile(c => char.IsLetterOrDigit(c) || c == '#' || c == '_').ToArray());
                        
                        if (targetVars.Contains(cleanText))
                        {
                            string fontName = "Helvetica";
                            if (word.Letters.Count > 0)
                            {
                                fontName = word.Letters[0].FontName;
                            }

                            locs.Add(new VariableLocation
                            {
                                Name = cleanText,
                                PageNumber = page.Number,
                                Rect = word.BoundingBox,
                                FontName = fontName
                                // FontSize is now derived from Rect.Height in ReplaceVariables
                            });
                        }
                    }
                }
            }
            return locs;
        }

        private class VariableLocation
        {
            public string Name { get; set; }
            public int PageNumber { get; set; }
            public UglyToad.PdfPig.Core.PdfRectangle Rect { get; set; }
            public string FontName { get; set; }
        }
    }
}
