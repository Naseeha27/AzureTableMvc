using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using AzureTableMvc.Models;
using Microsoft.Extensions.Configuration;

namespace AzureTableMvc.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        private const string TableName = "cosmicworks-products";

        public TableStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Storage");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Storage connection string is missing. Set ConnectionStrings:Storage in appsettings or user-secrets.");

            _tableClient = new TableClient(connectionString, TableName);
            _tableClient.CreateIfNotExists();
        }

        public async Task UpsertProductAsync(Product product)
        {
            await _tableClient.UpsertEntityAsync(product, TableUpdateMode.Replace);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var list = new List<Product>();
            await foreach (var p in _tableClient.QueryAsync<Product>())
            {
                list.Add(p);
            }
            return list;
        }
    }
}
