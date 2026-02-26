// File: Services/CompatibilityLogic.cs
using System.Collections.Generic;

namespace BloodBankManager.Services
{
    public static class CompatibilityLogic
    {
        // Key: Nhóm máu người nhận | Value: Danh sách nhóm máu có thể nhận
        public static readonly Dictionary<string, List<string>> AllowedDonors = new()
        {
            { "O", new List<string> { "O" } },
            { "A", new List<string> { "A", "O" } },
            { "B", new List<string> { "B", "O" } },
            { "AB", new List<string> { "A", "B", "AB", "O" } }
        };
    }
}