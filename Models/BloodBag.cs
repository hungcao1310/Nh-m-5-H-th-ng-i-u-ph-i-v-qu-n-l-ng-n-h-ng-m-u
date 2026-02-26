// File: Models/BloodBag.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace BloodBankManager.Models
{
    public class BloodBag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string BloodType { get; set; } = string.Empty; // O, A, B, AB

        public DateTime CollectionDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsAvailable { get; set; } = true; // true: còn trong kho, false: đã xuất
    }
}