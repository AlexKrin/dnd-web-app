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
            Console.ReadKey();
            File.WriteAllText(filePathCompaing, json);
        }

        public static Campaign LoadCampaign(string filePathCompaing)
        {
            if (File.Exists(filePathCompaing))
            {
                string json = File.ReadAllText(filePathCompaing);
                Campaign compaing = JsonSerializer.Deserialize<Campaign>(json);
                if (compaing == null)
                {
                    Console.WriteLine("Файл пуст");
                    Console.ReadKey();
                    return compaing;
                }

                return compaing;
            }
            else
            {
                //Перенести в ConsoleUI вывод ошибки
                Console.WriteLine("Файл не найден.");
                Console.ReadKey();
                return null;
            }
        }
    }
}
