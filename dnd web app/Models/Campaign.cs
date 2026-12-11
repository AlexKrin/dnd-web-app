using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using dnd_web_app.Services;

[assembly: InternalsVisibleTo("DndApp.Tests")]

namespace dnd_web_app.Models
{
    internal class Campaign
    {
        public List<Character> Characters { get; private set; } = new();
        public StoryGraphManager StoryGrafManager { get; private set; } = new();

        [JsonConstructor]
        public Campaign(List<Character> characters, StoryGraphManager storyGrafManager)
        {
            Characters = characters;
            StoryGrafManager = storyGrafManager;
        }

        public Campaign()
        {
            Characters = new List<Character>();
            StoryGrafManager = new StoryGraphManager();
        }
    }
}
