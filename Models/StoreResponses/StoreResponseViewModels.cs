using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace training_checklist.Models.StoreResponses
{
    public class StoreResponseListItem
    {
        public int ChecklistItemId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? AuditorReason { get; set; }
        public string? Cause { get; set; }
        public string? FixPlan { get; set; }
    }

    public class StoreResponseEditViewModel
    {
        public int ChecklistId { get; set; }
        public List<StoreResponseListItem> Items { get; set; } = new();
    }
}



