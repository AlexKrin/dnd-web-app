using dnd_web_app.Models;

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
    }
}
