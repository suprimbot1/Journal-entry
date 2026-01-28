using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MauiApp6.Services
{
    public class PdfService
    {
        static PdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[]? GenerateJournalPdf(List<JournalEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return null;
            }

            try
            {
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(40);

                        page.Header().Text("Journal Entries Report")
                            .FontSize(24)
                            .Bold();

                        page.Content().Column(column =>
                        {
                            column.Spacing(20);

                            // Summary Section
                            column.Item().Column(subColumn =>
                            {
                                subColumn.Spacing(10);
                                subColumn.Item().Text($"Total Entries: {entries.Count}")
                                    .FontSize(12)
                                    .Bold();

                                subColumn.Item().Text($"Date Range: {entries.Last().Date:MMMM dd, yyyy} to {entries.First().Date:MMMM dd, yyyy}")
                                    .FontSize(12)
                                    .Bold();

                                subColumn.Item().Text($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm}")
                                    .FontSize(12)
                                    .Bold();
                            });

                            column.Item().LineHorizontal(1f);

                            // Entries Section
                            column.Item().Column(entriesColumn =>
                            {
                                entriesColumn.Spacing(15);

                                foreach (var entry in entries)
                                {
                                    entriesColumn.Item().Column(entryColumn =>
                                    {
                                        entryColumn.Spacing(8);

                                        // Entry Header
                                        entryColumn.Item().Text(entry.Date.ToString("MMMM dd, yyyy HH:mm"))
                                            .FontSize(14)
                                            .Bold();

                                        // Primary Mood
                                        if (!string.IsNullOrEmpty(entry.PrimaryMood))
                                        {
                                            entryColumn.Item().Text($"Mood: {entry.PrimaryMood}")
                                                .FontSize(11)
                                                .Italic();
                                        }

                                        // Secondary Moods
                                        if (entry.SecondaryMoods.Count > 0)
                                        {
                                            entryColumn.Item().Text($"Additional Moods: {string.Join(", ", entry.SecondaryMoods)}")
                                                .FontSize(11)
                                                .Italic();
                                        }

                                        // Tags
                                        if (entry.Tags.Count > 0)
                                        {
                                            entryColumn.Item().Text($"Tags: {string.Join(", ", entry.Tags)}")
                                                .FontSize(11)
                                                .Italic();
                                        }

                                        // Entry Text
                                        if (!string.IsNullOrEmpty(entry.Text))
                                        {
                                            entryColumn.Item().Text(entry.Text)
                                                .FontSize(11)
                                                .Justify();
                                        }

                                        entryColumn.Item().LineHorizontal(1f);
                                    });
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text($"Generated on {DateTime.Now:MMMM dd, yyyy}")
                            .FontSize(10);
                    });
                });

                return document.GeneratePdf();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating PDF: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> SavePdfToFile(byte[] pdfData, string filename)
        {
            try
            {
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(documentsPath, filename);

                await File.WriteAllBytesAsync(filePath, pdfData);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving PDF: {ex.Message}");
                return false;
            }
        }
    }
}
