using System.Linq;
using UnityEngine;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Character
{
    [CreateAssetMenu(fileName = "Character Holder", menuName = "Lunacy/Character Holder", order = 51)]
    public sealed class CharacterHolder : ScriptableObject
    {
        [field: SerializeField] 
        public CharacterUnit[] AllCharacters { get; private set; } = new CharacterUnit[0];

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