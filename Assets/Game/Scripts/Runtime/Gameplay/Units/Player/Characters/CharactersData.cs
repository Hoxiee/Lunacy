using System.Linq;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    [CreateAssetMenu(fileName = "Characters", menuName = "Lunacy/Characters", order = 51)]
    public sealed class CharactersData : ScriptableObject
    {
        [field: SerializeField] public CharacterBehaviour[] AllCharacters { get; private set; } = new CharacterBehaviour[0];

        public CharacterBehaviour GetCharacterById(string id)
        {
            return AllCharacters.First(ch => ch.Id == id);
        }

        public bool Contains(string id)
        {
            return AllCharacters.First(x => x.Id == id) != null;
        }
    }
}