using System;
using System.Collections.Generic;

namespace HotWorkPermitWeb.Models
{
    public class HotWorkPermitModel
    {
        // Constructor
        public HotWorkPermitModel()
        {
            Date = DateTime.Today; // default today's date
            Time = DateTime.Now.ToString("hh:mm tt"); // default current time

            // Pre-populate with one default TestingRecord
            TestingRecords.Add(new TestingRecord());
        }

        // General Info
        public DateTime Date { get; set; }
        public string Time { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string InchargeName { get; set; } = string.Empty;
        public string NatureOfWork { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string EquipmentDetails { get; set; } = string.Empty;
        public string ContractorName { get; set; } = string.Empty;

        // Checklist
        public List<string> ChecklistItems { get; set; } = new List<string>();
        public List<string> ChecklistResponses { get; set; } = new List<string>();

        // Commissioned Checklist
        public List<string> CommissionedChecklistItems { get; set; } = new List<string>();
        public List<string> CommissionedChecklistResponses { get; set; } = new List<string>();

        // Testing Records
        public List<TestingRecord> TestingRecords { get; set; } = new List<TestingRecord>();

        // Extra Info
        public bool IsAdditionalPermitAttached { get; set; }
        public string AdditionalInfo { get; set; } = string.Empty;
    }

    public class TestingRecord
    {
        public TestingRecord()
        {
            // Dynamically use current date and time for default values
            DateOfWork = DateTime.Now.ToString("yyyy-MM-dd");
            TimeFrom = DateTime.Now.ToString("HH:mm"); // 24-hour format
            TimeTo = DateTime.Now.AddHours(1).ToString("HH:mm"); // +1 hour default
        }

        public string DateOfWork { get; set; } = string.Empty;
        public string TimeFrom { get; set; } = string.Empty;
        public string TimeTo { get; set; } = string.Empty;
        public string LEL { get; set; } = string.Empty;
        public string UEL { get; set; } = string.Empty;
        public string NoOfWorkmen { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
