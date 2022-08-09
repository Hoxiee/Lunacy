using System.Linq;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Units.Character
{
    [CreateAssetMenu(fileName = "Characters", menuName = "Lunacy/Characters", order = 51)]
    public sealed class CharactersHolder : ScriptableObject
    {
        [field: SerializeField] public CharacterUnit[] AllCharacters { get; private set; } = new CharacterUnit[0];

        public CharacterUnit GetCharacterById(string id)
        {
            return AllCharacters.First(ch => ch.Id == id);
        }

        public bool Contains(string id)
        {
            return AllCharacters.First(x => x.Id == id) != null;
        }
    }
}