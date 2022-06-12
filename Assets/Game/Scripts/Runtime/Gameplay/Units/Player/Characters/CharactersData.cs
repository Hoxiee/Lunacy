using System.Linq;
using UnityEngine;

namespace Lunacy.Gameplay.Units.Player.Characters
{
    [CreateAssetMenu(fileName = "Characters", menuName = "Lunacy/Characters", order = 51)]
    public sealed class CharactersData : ScriptableObject
    {
        [field: SerializeField] public CharacterBehaviour[] AllCharacters { get; private set; }

        public CharacterBehaviour GetCharacterById(string id)
        {
            return AllCharacters.First(ch => ch.ID == id);
        }
    }
}