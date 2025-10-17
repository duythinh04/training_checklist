using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace training_checklist.ViewModels.Checklists
{
    public class ChecklistCreateViewModel
    {
        [Required]
        public int StoreId { get; set; }
        public List<QuestionItem> Questions { get; set; } = new();
    }

    public class QuestionItem
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public bool IsPass { get; set; } = true;
        public string? Reason { get; set; }
    }
}


