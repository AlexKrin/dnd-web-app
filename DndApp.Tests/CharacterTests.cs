using dnd_web_app.Models;
using System.Runtime.InteropServices;
using dnd_web_app.Services;

namespace DndApp.Tests
{
    public class CharacterTests
    {
        [Fact]
        public void NonNullCharacterIDValue()
        {
            Character character = new Character("John Doe", "Human", "Medium", 5, 15, 100, 2, 10, 10, 10, 10, 10, 10, new List<string>());
            Assert.NotEqual(Guid.Empty, character.CharacterId);
            Assert.NotNull(character.CharacterId);
        }

        [Fact]
        public void DifferentCharacterID()
        {
            Character character1 = new Character("John Doe", "Human", "Medium", 5, 15, 100, 2, 10, 10, 10, 10, 10, 10, new List<string>());
            Character character2 = new Character("John Doe", "Human", "Medium", 2, 2, 120, 4, 7, 15, 10, 10, 11, 10, new List<string>());
            Assert.NotEqual(character1.CharacterId, character2.CharacterId);
        }

        [Fact]
        public void PreservingTheCharacterIDUponCreationAlongWithTheID()
        {
            Guid? guid = Guid.NewGuid();
            Character character = new Character("John Doe", "Human", "Medium", 5, 15, 100, 2, 10, 10, 10, 10, 10, 10, new List<string>(), false, false, false, false, false, false, guid);
            Assert.Equal(character.CharacterId, guid);
        }

        [Fact]
        public void ChangesToCharacterIDAfterSaving()
        {
            Character character = new Character("John Doe", "Human", "Medium", 5, 15, 100, 2, 10, 10, 10, 10, 10, 10, new List<string>());
            Campaign campaignOut = new Campaign();

            File.Delete("filePathCompaingTests");

            campaignOut.Characters.Add(character);
            SaveManager.SaveCampaign(campaignOut, "filePathCompaingTests");
            Campaign campaignIn = new Campaign();
            campaignIn = SaveManager.LoadCampaign("filePathCompaingTests");

            Assert.Equal(character.CharacterId, campaignIn.Characters[0].CharacterId);
        }
    }
}
