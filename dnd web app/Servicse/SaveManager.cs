using dnd_web_app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace dnd_web_app.Servicse
{
    internal class SaveManager
    {
        public static void SaveCompaing(Campaing compaing, string filePathCompaing)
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

        public static Campaing LoadCompaing(string filePathCompaing)
        {
            if (File.Exists(filePathCompaing))
            {
                string json = File.ReadAllText(filePathCompaing);
                Campaing compaing = JsonSerializer.Deserialize<Campaing>(json);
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
