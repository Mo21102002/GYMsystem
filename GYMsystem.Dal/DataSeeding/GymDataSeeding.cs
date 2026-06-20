using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.DbContext;
using Microsoft.Extensions.Logging;

namespace GYMsystem.Dal.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GYMDbcontext dbcontext,string seedFolderPath, ILogger logger,CancellationToken ct = default)
        {
            try
            {
                
                if (!dbcontext.Plans.Any())
                {
                  var plans =  LoadDataFromJsonFile<Plan>(seedFolderPath, "plans.json");
                    if (plans.Any())
                    {
                        await dbcontext.Plans.AddRangeAsync(plans);
                        await dbcontext.SaveChangesAsync();
                        logger.LogInformation($"Seeding Plans With Count{plans.Count}");
                    }

                }
            }
            catch(Exception ex)
            {
                logger.LogError(ex.Message);
            }
        }

        public static List<T> LoadDataFromJsonFile<T>(string FolderPath, string FileName)
        {
            var filePath = Path.Combine(FolderPath, FileName);
            if (File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var Data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };


            var result = JsonSerializer.Deserialize<List<T>>(Data, options) ?? [];
            return result;

        }
    }
}
