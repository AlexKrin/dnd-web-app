using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DndApp.Tests")]

namespace dnd_web_app.Models
{
    internal class Character
    {
        public string Name { get; private set; }
        public string Type { get; private set; }
        public string Size { get; private set; }
        public int ArmorClass { get; private set; }
        public int Speed { get; private set; }
        public int Danger { get; private set; }
        public int Health { get; private set; }
        public int ProficiencyBonus { get; private set; }

        public int Strong { get; private set; }
        public bool StrongSavingThrow { get; private set; }

        public int Dexterity { get; private set; }
        public bool DexteritySavingThrow { get; private set; }
        public int Initiative { get; private set; }

        public int Physique { get; private set; }
        public bool PhysiqueSavingThrow { get; private set; }

        public int Intelligence { get; private set; }
        public bool IntelligenceSavingThrow { get; private set; }


        public int Wisdom { get; private set; }
        public bool WisdomSavingThrow { get; private set; }

        public int Charisma { get; private set; }
        public bool CharismaSavingThrow { get; private set; }

        public Guid? CharacterId { get; private set; }

        public List<string> AdditionalInformation { get; private set; } = new();

        [JsonConstructor]
        public Character(string name, string type, string size, int danger, int armorClass, int health, int proficiencyBonus,
                int strong, int dexterity, int physique, int intelligence, int wisdom, int charisma, List<string> additionalInformation,
                bool strongSavingThrow = false, bool dexteritySavingThrow = false, bool physiqueSavingThrow = false, bool intelligenceSavingThrow = false, bool wisdomSavingThrow = false, bool charismaSavingThrow = false, Guid? characterId = null)

        {
            Name = name;
            Type = type;
            Size = size;
            Danger = danger;
            ArmorClass = armorClass;
            Health = health;
            ProficiencyBonus = proficiencyBonus;
            Strong = strong;
            Dexterity = dexterity;
            Physique = physique;
            Intelligence = intelligence;
            Wisdom = wisdom;
            Charisma = charisma;
            Initiative = GetModifier(Dexterity);
            StrongSavingThrow = strongSavingThrow;
            DexteritySavingThrow = dexteritySavingThrow;
            PhysiqueSavingThrow = physiqueSavingThrow;
            IntelligenceSavingThrow = intelligenceSavingThrow;
            WisdomSavingThrow = wisdomSavingThrow;
            CharismaSavingThrow = charismaSavingThrow;
            AdditionalInformation = additionalInformation;

            if (characterId == null)
            {
                characterId = Guid.NewGuid();
                CharacterId = characterId;
            }
            else
            {   
                CharacterId = characterId;
            }
        }

        public int GetModifier(int abilityScore)
        {
            abilityScore = (abilityScore - 10) / 2;
            return abilityScore;
        }

        public void TakeDamage(int damage)
        {
            if (Health - damage >= 0)
            {
                Health -= damage;
            }
            else
            {
                Health = 0;
            }
        }

        public void EditAdditionalParameter(string stringParameter, int index)
        {
            AdditionalInformation[index] = stringParameter;
        }

        public void EditStringParameter(string stringParameter, int index)
        {
            switch (index)
            {
                case 1:
                    Name = stringParameter;
                    break;
                case 2:
                    Type = stringParameter;
                    break;
                case 3:
                    Size = stringParameter;
                    break;

            }
        }

        public void EditInrParameter(int intParameter, int index)
        {
            switch (index)
            {
                case 4:
                    Danger = intParameter;
                    break;
                case 5:
                    ArmorClass = intParameter;
                    break;
                case 6:
                    Speed = intParameter;
                    break;
                case 7:
                    Health = intParameter;
                    break;
                case 8:
                    Strong = intParameter;
                    break;
                case 9:
                    Dexterity = intParameter;
                    break;
                case 10:
                    Physique = intParameter;
                    break;
                case 11:
                    Intelligence = intParameter;
                    break;
                case 12:
                    Wisdom = intParameter;
                    break;
                case 13:
                    Charisma = intParameter;
                    break;
            }
        }
    }
}
