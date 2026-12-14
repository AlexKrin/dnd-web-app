using dnd_web_app.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

[assembly: InternalsVisibleTo("DndApp.Tests")]

namespace dnd_web_app.Services
{
    internal class SaveManager
    {
        public static void SaveCampaign(Campaign compaing, string filePathCompaing)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(compaing);
            Console.WriteLine(json);
            File.WriteAllText(filePathCompaing, json);
        }

        public static Campaign? LoadCampaign(string filePathCompaing)
        {
                string json = File.ReadAllText(filePathCompaing);
                Campaign compaing = JsonSerializer.Deserialize<Campaign>(json);
                
                return compaing;
        }
    }
}
