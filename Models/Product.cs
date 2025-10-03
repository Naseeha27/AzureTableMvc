using System;
using Azure;
using Azure.Data.Tables;

namespace AzureTableMvc.Models
{
    public class Product : ITableEntity
    {
        // Required by ITableEntity
        public string PartitionKey { get; set; } = string.Empty;
        public string RowKey { get; set; } = string.Empty;
        public ETag ETag { get; set; } = ETag.All;
        public DateTimeOffset? Timestamp { get; set; }

        // Your data fields
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public bool Clearance { get; set; }
    }
}
