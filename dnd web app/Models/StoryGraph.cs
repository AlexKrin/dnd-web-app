using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace dnd_web_app.Models
{
    internal class StoryGraph
    {
        public long Id { get; private set; }
        public string Title { get; private set; }
        public string Content { get; private set; }
        public List<long> NextsGraphs { get; private set; } = new List<long>();

        private static Random _random = new Random();

        [JsonConstructor]
        public StoryGraph(long id, string title, string content, List<long> nextsGraphs)
        {
            Id = id;
            Title = title;
            Content = content;
            NextsGraphs = nextsGraphs;
        }

        public StoryGraph(string title, string content)
        {
            Id = CreateId();
            Title = title;
            Content = content;
        }

        public static long CreateId()
        {
            string result = "";

            for (int i = 0; i < 10; i++)
            {
                result += _random.Next(0, 10);
            }

            long id = long.Parse(result);

            return id;
        }

        //Метод AddNextGraph добавляет идентификатор следующего графа в список NextsGraphs,
        //если он еще не присутствует в списке. Это позволяет создавать связи между графами и строить структуру сюжета.
        public void AddNextGraph(long graphId)
        {
            if (!NextsGraphs.Contains(graphId))
            {
                NextsGraphs.Add(graphId);
            }
        }

        public void RemoveNextGraph(long graphId)
        {
            if (NextsGraphs.Contains(graphId))
            {
                if (NextsGraphs.Count > 0)
                {
                    for (int i = 0; NextsGraphs.Count > i; i++)
                    {
                        if (NextsGraphs[i] == graphId)
                        {
                            NextsGraphs.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }
}

