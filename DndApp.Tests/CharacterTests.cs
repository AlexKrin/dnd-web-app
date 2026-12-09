using dnd_web_app.Models;

namespace DndApp.Tests
{
    public class CharacterTests
    {
        [Fact]
        public void Test1()
        {
            Character character = new Character("John Doe", "Human", "Medium", 5, 15, 100, 2, 10, 10, 10, 10, 10, 10, new List<string>());
            Assert.NotNull(character.CharacterId);
        }
    }
}
