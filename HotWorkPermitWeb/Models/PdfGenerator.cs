using System;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using HotWorkPermitWeb.Models;

namespace HotWorkPermitWeb.Models
{
    public class PdfGenerator
    {
        public static byte[] CreateHotWorkPermitPdf(HotWorkPermitModel model, string circlePath)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 30, 30, 40, 30);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont("Helvetica", 16, Font.BOLD);
                var sectionFont = FontFactory.GetFont("Helvetica", 12, Font.BOLD);
                var normalFont = FontFactory.GetFont("Helvetica", 10);

                // ---- Header ----
                doc.Add(new Paragraph("L&T Energy - Carbonite Solutions", titleFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("HOT WORK PERMIT", titleFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(" ") { SpacingBefore = 5f, SpacingAfter = 5f });

                // ---- General Info ----
                doc.Add(new Paragraph("General Information", sectionFont));
                doc.Add(new Paragraph(" ") { SpacingBefore = 2f, SpacingAfter = 2f });

                PdfPTable infoTable = new PdfPTable(2);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 35, 65 });

                AddInfoRow(infoTable, "Date:", model.Date.ToString("yyyy-MM-dd"));
                AddInfoRow(infoTable, "Time (AM/PM):", model.Time);
                AddInfoRow(infoTable, "Exact Location of Work:", model.Location);
                AddInfoRow(infoTable, "Name of Incharge:", model.InchargeName);
                AddInfoRow(infoTable, "Nature of Work:", model.NatureOfWork);
                AddInfoRow(infoTable, "Area:", model.Area);
                AddInfoRow(infoTable, "Equipment to be used (Certificate No if any):", model.EquipmentDetails);
                AddInfoRow(infoTable, "Name of Contractor:", model.ContractorName);

                doc.Add(infoTable);

                // ---- Main Checklist ----
                doc.Add(new Paragraph("Checklist Before Issuing the Permit", sectionFont));
                doc.Add(new Paragraph(" ") { SpacingBefore = 2f, SpacingAfter = 2f });

                PdfPTable checklistTable = new PdfPTable(5);
                checklistTable.WidthPercentage = 100;
                checklistTable.SetWidths(new float[] { 5, 65, 10, 10, 10 });

                AddChecklistHeader(checklistTable, "No.");
                AddChecklistHeader(checklistTable, "Checklist Item");
                AddChecklistHeader(checklistTable, "Y");
                AddChecklistHeader(checklistTable, "N");
                AddChecklistHeader(checklistTable, "NA");

                for (int i = 0; i < model.ChecklistItems.Count; i++)
                {
                    string response = "";
                    if (model.ChecklistResponses != null && i < model.ChecklistResponses.Count)
                    {
                        response = model.ChecklistResponses[i] ?? "";
                    }

                    checklistTable.AddCell(new Phrase((i + 1).ToString(), normalFont));
                    checklistTable.AddCell(new Phrase(model.ChecklistItems[i], normalFont));

                    AddRadioImageCell(checklistTable, response == "Y", circlePath);
                    AddRadioImageCell(checklistTable, response == "N", circlePath);
                    AddRadioImageCell(checklistTable, response == "NA", circlePath);
                }


                doc.Add(checklistTable);

                // ---- Commissioned Checklist ----
                doc.Add(new Paragraph(" ") { SpacingBefore = 5f });
                doc.Add(new Paragraph("Points related to Commissioned Areas (If Applicable)", sectionFont));
                doc.Add(new Paragraph(" ") { SpacingBefore = 2f, SpacingAfter = 2f });

                PdfPTable commissionedTable = new PdfPTable(5);
                commissionedTable.WidthPercentage = 100;
                commissionedTable.SetWidths(new float[] { 5, 65, 10, 10, 10 });

                AddChecklistHeader(commissionedTable, "No.");
                AddChecklistHeader(commissionedTable, "Checklist Item");
                AddChecklistHeader(commissionedTable, "Y");
                AddChecklistHeader(commissionedTable, "N");
                AddChecklistHeader(commissionedTable, "NA");

                for (int i = 0; i < model.CommissionedChecklistItems.Count; i++)
                {
                    string response = (model.CommissionedChecklistResponses != null && i < model.CommissionedChecklistResponses.Count)
                    ? model.CommissionedChecklistResponses[i] : "";
                    commissionedTable.AddCell(new Phrase((i + 1).ToString(), normalFont));
                    commissionedTable.AddCell(new Phrase(model.CommissionedChecklistItems[i], normalFont));

                    AddRadioImageCell(commissionedTable, response == "Y", circlePath);
                    AddRadioImageCell(commissionedTable, response == "N", circlePath);
                    AddRadioImageCell(commissionedTable, response == "NA", circlePath);
                }

                doc.Add(commissionedTable);

                // ---- Additional Permit Info ----
                doc.Add(new Paragraph("Additional permit required and/or attached: " +
                    (model.IsAdditionalPermitAttached ? "Yes" : "No"), normalFont));

                doc.NewPage();

                // ---- Testing Records ----
                doc.Add(new Paragraph("TESTING RECORD", sectionFont));
                doc.Add(new Paragraph(" ") { SpacingBefore = 2f, SpacingAfter = 2f });

                PdfPTable testTable = new PdfPTable(7);
                testTable.WidthPercentage = 100;
                testTable.SetWidths(new float[] { 12, 10, 10, 10, 10, 10, 38 });

                string[] testHeaders = {
                    "Date of Work", "From", "To", "LEL %", "UEL %", "No. of Workmen", "Remarks"
                };
                foreach (var head in testHeaders)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(head, FontFactory.GetFont("Helvetica", 10, Font.BOLD)));
                    cell.BackgroundColor = new BaseColor(230, 230, 230);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    testTable.AddCell(cell);
                }

                if (model.TestingRecords != null)
                {
                    foreach (var rec in model.TestingRecords)
                    {
                        testTable.AddCell(new Phrase(rec.DateOfWork, normalFont));
                        testTable.AddCell(new Phrase(rec.TimeFrom, normalFont));
                        testTable.AddCell(new Phrase(rec.TimeTo, normalFont));
                        testTable.AddCell(new Phrase(rec.LEL, normalFont));
                        testTable.AddCell(new Phrase(rec.UEL, normalFont));
                        testTable.AddCell(new Phrase(rec.NoOfWorkmen, normalFont));
                        testTable.AddCell(new Phrase(rec.Remarks, normalFont));
                    }
                }

                // Pad empty rows if fewer than 6
                int padRows = 6 - (model.TestingRecords?.Count ?? 0);
                for (int i = 0; i < padRows; i++)
                {
                    for (int j = 0; j < 7; j++)
                        testTable.AddCell(" ");
                }

                doc.Add(testTable);

                // ---- Special Instructions ----
                doc.Add(new Paragraph(" ") { SpacingBefore = 10f });
                doc.Add(new Paragraph("Special Instructions:", sectionFont));
                string[] instructions = {
                    "1. This permit must be available at the work site at all times.",
                    "2. Location & Description of work must be clearly indicated by the permittee.",
                    "3. Terms applicable must be clearly indicated by the permittee.",
                    "4. All precautions given in permit must be strictly adhered to by the permittee.",
                    "5. This permit shall be renewed each day only after checking all the compliance jointly by L&T and the Contractor.",
                    "6. Permit renewal—for not more than 7 times including the issue date.",
                    "7. Permit shall be returned to issuer after completing the job.",
                    "8. If number of workmen 1-5 in an isolated area, REGULAR PATROLLING BY SUPERVISOR REQUIRED & EMERGENCY CONTACT NUMBER OF THE LONE / SINGLE WORKMAN TO BE AVAILABLE WITH SUPERVISOR / SECURITY & VICE-VERSA."
                };
                foreach (var line in instructions)
                {
                    doc.Add(new Paragraph(line, normalFont));
                }

                // ---- Additional Info ----
                doc.Add(new Paragraph(" ") { SpacingBefore = 10f });
                doc.Add(new Paragraph("Additional Information (if any):", sectionFont));
                PdfPTable infoBox = new PdfPTable(1);
                infoBox.WidthPercentage = 100;
                PdfPCell textBox = new PdfPCell(new Phrase(model.AdditionalInfo ?? "", normalFont));
                textBox.MinimumHeight = 60f;
                textBox.Padding = 5f;
                infoBox.AddCell(textBox);
                doc.Add(infoBox);

                // ---- Signatures ----
                doc.Add(new Paragraph(" ") { SpacingBefore = 10f });
                doc.Add(new Paragraph("TO BE SIGNED AFTER CHECKING FOR THE COMPLIANCE", sectionFont));
                doc.Add(new Paragraph("All the points mentioned in the above checklist have been checked & found OK.", normalFont));

                PdfPTable sig1 = new PdfPTable(3);
                sig1.WidthPercentage = 100;
                sig1.SetWidths(new float[] { 30, 40, 30 });

                AddInfoRow(sig1, "Person", "Remark", "Signature");
                AddInfoRow(sig1, "Permit Initiator", "", "");
                AddInfoRow(sig1, "L&T Engineer", "", "");
                AddInfoRow(sig1, "L&T EHSO", "", "");
                AddInfoRow(sig1, "Issuing Authority", "", "");

                doc.Add(sig1);
                doc.Add(new Paragraph(" ") { SpacingBefore = 10f });
                doc.Add(new Paragraph("TO BE SIGNED AFTER THE WORK IS OVER.", sectionFont));
                doc.Add(new Paragraph("I hereby confirm that permitted area cleared and safe for use.", normalFont));

                PdfPTable sig2 = new PdfPTable(3);
                sig2.WidthPercentage = 100;
                sig2.SetWidths(new float[] { 30, 40, 30 });

                AddInfoRow(sig2, "Person", "Remark", "Signature");
                AddInfoRow(sig2, "Permit Initiator", "", "");
                AddInfoRow(sig2, "L&T Engineer", "", "");
                AddInfoRow(sig2, "L&T EHSO", "", "");
                AddInfoRow(sig2, "Issuing Authority", "", "");

                doc.Add(sig2);

                doc.Close();
                return ms.ToArray();
            }
        }

        // ---- Helpers ----
        private static void AddInfoRow(PdfPTable table, string col1, string col2)
        {
            table.AddCell(new Phrase(col1, FontFactory.GetFont("Helvetica", 10, Font.BOLD)));
            table.AddCell(new Phrase(col2, FontFactory.GetFont("Helvetica", 10)));
        }

        private static void AddInfoRow(PdfPTable table, string col1, string col2, string col3)
        {
            table.AddCell(new Phrase(col1, FontFactory.GetFont("Helvetica", 10)));
            table.AddCell(new Phrase(col2, FontFactory.GetFont("Helvetica", 10)));
            table.AddCell(new Phrase(col3, FontFactory.GetFont("Helvetica", 10)));
        }

        private static void AddChecklistHeader(PdfPTable table, string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, FontFactory.GetFont("Helvetica", 10, Font.BOLD)));
            cell.BackgroundColor = new BaseColor(230, 230, 230);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cell);
        }

        private static void AddRadioImageCell(PdfPTable table, bool isSelected, string imagePath)
        {
            if (isSelected && File.Exists(imagePath))
            {
                var img = Image.GetInstance(imagePath);
                img.ScaleAbsolute(8f, 8f);

                PdfPCell cell = new PdfPCell(img, false);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                table.AddCell(cell);
            }
            else
            {
                PdfPCell empty = new PdfPCell(new Phrase(""));
                empty.HorizontalAlignment = Element.ALIGN_CENTER;
                empty.VerticalAlignment = Element.ALIGN_MIDDLE;
                table.AddCell(empty);
            }
        }
    }
}
