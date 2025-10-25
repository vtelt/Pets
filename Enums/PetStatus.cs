using System.Collections.Generic;

namespace PetStoreApiFramework.Enums
{
    public static class PetStatus
    {
        public static readonly Dictionary<string, string> Status = new()
        {
            { "Available", "available" },
            { "Pending", "pending" },
            { "Sold", "sold" }
        };
    }
}
