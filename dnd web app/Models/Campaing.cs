using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using dnd_web_app.Servicse;
namespace dnd_web_app.Models
{
    internal class Campaing
    {
        public List<Character> Characters { get; private set; } = new();
        public StoryGraphManager StoryGrafManager { get; private set; } = new();

        [JsonConstructor]
        public Campaing(List<Character> characters, StoryGraphManager storyGrafManager)
        {
            Characters = characters;
            StoryGrafManager = storyGrafManager;
        }

        public Campaing()
        {
            Characters = new List<Character>();
            StoryGrafManager = new StoryGraphManager();
        }
    }
}
