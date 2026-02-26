// File: DTOs/DispatchRequestDTO.cs
using System.ComponentModel.DataAnnotations;

namespace BloodBankManager.DTOs
{
    public class DispatchRequestDTO
    {
        [Required]
        public string PatientBloodType { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Quantity { get; set; } // Số lượng túi máu cần xuất
    }
}