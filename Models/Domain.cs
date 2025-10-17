using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace training_checklist.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = string.Empty; // "Auditor" or "Store"

        public int? StoreId { get; set; } 
        public Store? Store { get; set; }
    }

    public class Store
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Code { get; set; }

        public User? User { get; set; }

    }

    public class Question
    {
        public int Id { get; set; }

        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

    }

    public class Checklist
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public Store Store { get; set; } = null!;

        public int AuditorUserId { get; set; }
        public User AuditorUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(30)]
        public string Status { get; set; } = "PendingStoreResponse"; // PendingStoreResponse, StoreResponded, Completed

        public List<ChecklistItem> Items { get; set; } = new();
    }

    public class ChecklistItem
    {
        public int Id { get; set; }

        public int ChecklistId { get; set; }
        public Checklist Checklist { get; set; } = null!;

        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        public bool IsPass { get; set; }

        [MaxLength(1000)]
        public string? Reason { get; set; } // required when IsPass == false (validated in UI/server)

        public StoreResponse? StoreResponse { get; set; }
    }

    public class StoreResponse
    {
        public int Id { get; set; }
        public int ChecklistItemId { get; set; }
        public ChecklistItem ChecklistItem { get; set; } = null!;

        [MaxLength(1000)]
        public string? Cause { get; set; }

        [MaxLength(1000)]
        public string? FixPlan { get; set; }

        public List<ResponseImage> Images { get; set; } = new();
    }

    public class ResponseImage
    {
        public int Id { get; set; }
        public int StoreResponseId { get; set; }
        public StoreResponse StoreResponse { get; set; } = null!;

        [Required, MaxLength(500)]
        public string FilePath { get; set; } = string.Empty; // relative path stored
    }
}



