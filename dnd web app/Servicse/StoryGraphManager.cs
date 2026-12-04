using dnd_web_app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace dnd_web_app.Servicse
{
    class StoryGraphManager
    {
        public List<StoryGraph> StoryGrafs { get; private set; } = new List<StoryGraph>();


        public StoryGraphManager()
        {
            StoryGrafs = new List<StoryGraph>();
        }

        [JsonConstructor]
        public StoryGraphManager(List<StoryGraph> storyGrafs)
        {
            StoryGrafs = storyGrafs;
        }

        public void AddStoryGraf(StoryGraph storyGraf)
        {
            //Интерфейс вызывает метод AddStoryGraf, передавая ему объект StoryGraf который уже создан.
            StoryGrafs.Add(storyGraf);
        }

        public void RemoveStoryGraf(long id)
        {
            for (int i = 0; i < StoryGrafs.Count; i++)
            {
                if (StoryGrafs[i].Id == id)
                {
                    List<long> removingId = StoryGrafs[i].NextsGraphs;
                    for (int j = 0; j < StoryGrafs.Count; j++)
                    {
                        for (int k = 0; k < removingId.Count; k++)
                        {
                            if (StoryGrafs[j].NextsGraphs.Contains(id))
                            {
                                StoryGrafs[j].NextsGraphs.Remove(id);
                                break;
                            }
                        }

                    }
                    StoryGrafs.RemoveAt(i);
                    break;
                }
            }
        }
    }
}
