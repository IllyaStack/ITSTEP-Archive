using Azure.Storage.Blobs;
using Microsoft.Extensions.Azure;

namespace Youtube_1._0
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //** 1. Add Service - Azure Blob Storage
            builder.Services.AddAzureClients(clientBuilder => {
                clientBuilder.AddBlobServiceClient(
                    builder.Configuration.GetConnectionString("AzuteStorageConnectionString"));
            });

            //** 2. Add Parameters to Azure Blob Storage 
            builder.Services.AddSingleton(x =>
            {
                var connectionString = builder.Configuration["AzureStorage:ConnectionString"];
                var containerName = builder.Configuration["AzureStorage:ContainerName"];
                var blobServiceClient = new BlobServiceClient(connectionString);
                var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
                blobContainerClient.CreateIfNotExists();
                return blobContainerClient;
            });


//=========================================================================================================


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
