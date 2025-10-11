using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;
using SkillTrackPro.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SkillTrackPro.Services
{
    public class PdfService
    {
        public byte[] GenerateSkillReport(IEnumerable<Skill> skills)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Prepare chart images
            var skillLevelsChart = GeneratePieChart(skills);
            var progressChart = GenerateProgressBars(skills);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text("Skill Report")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().Column(col =>
                    {
                        col.Spacing(15);

                        // Table of skills
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("ID").Bold();
                                header.Cell().Text("Name").Bold();
                                header.Cell().Text("Level").Bold();
                                header.Cell().Text("Progress").Bold();
                            });

                            foreach (var skill in skills)
                            {
                                table.Cell().Text(skill.Id.ToString());
                                table.Cell().Text(skill.Name);
                                table.Cell().Text(skill.Level);
                                table.Cell().Text($"{skill.Progress}%");
                            }
                        });

                        // Charts
                        col.Item().Text("Skill Level Distribution").Bold().FontSize(14);
                        col.Item().Image(skillLevelsChart);

                        col.Item().Text("Progress Overview").Bold().FontSize(14);
                        col.Item().Image(progressChart);
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generated on ");
                            x.Span(System.DateTime.Now.ToString("g")).SemiBold();
                        });
                });
            });

            return document.GeneratePdf();
        }

        // --- Pie Chart for Skill Levels ---
        private byte[] GeneratePieChart(IEnumerable<Skill> skills)
        {
            var levelGroups = skills
                .GroupBy(s => s.Level)
                .Select(g => new { Level = g.Key, Count = g.Count() })
                .ToList();

            int width = 400, height = 300;
            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);

            var total = levelGroups.Sum(g => g.Count);
            float startAngle = -90f;
            var colors = new[] { SKColors.Blue, SKColors.Green, SKColors.Orange };

            for (int i = 0; i < levelGroups.Count; i++)
            {
                var sweepAngle = 360f * levelGroups[i].Count / total;
                using var paint = new SKPaint
                {
                    Style = SKPaintStyle.Fill,
                    Color = colors[i % colors.Length]
                };

                var rect = new SKRect(20, 20, width - 20, height - 20);
                canvas.DrawArc(rect, startAngle, sweepAngle, true, paint);

                startAngle += sweepAngle;
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        // --- Progress Bars Chart ---
        private byte[] GenerateProgressBars(IEnumerable<Skill> skills)
        {
            int width = 400, height = 25 * skills.Count() + 40;
            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);

            var barPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = SKColors.SkyBlue };
            var textPaint = new SKPaint { Color = SKColors.Black, TextSize = 14 };

            int y = 20;
            foreach (var skill in skills)
            {
                // Skill name
                canvas.DrawText(skill.Name, 10, y + 15, textPaint);

                // Progress bar background
                var bgRect = new SKRect(120, y, width - 20, y + 20);
                using (var bgPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = SKColors.LightGray })
                {
                    canvas.DrawRect(bgRect, bgPaint);
                }

                // Filled progress
                var fgRect = new SKRect(120, y, 120 + (skill.Progress / 100f) * (width - 140), y + 20);
                canvas.DrawRect(fgRect, barPaint);

                // Progress percentage
                canvas.DrawText($"{skill.Progress}%", width - 50, y + 15, textPaint);

                y += 30;
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }
    }
}
