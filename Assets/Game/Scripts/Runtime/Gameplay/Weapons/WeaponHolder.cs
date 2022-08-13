using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Scripts.Runtime.Gameplay.Weapons
{
    [CreateAssetMenu(fileName = "Weapon Holder", menuName = "Lunacy/Weapon Holder", order = 51)]
    public sealed class WeaponHolder : ScriptableObject
    {
        [field: SerializeField]
        public List<Weapon> AllWeapons { get; private set; } = new();

        public Weapon GetWeaponById(string id)
        {
            return AllWeapons.First(ch => ch.Id == id); 
        }

        public bool Contains(string id)
        {
            return !string.IsNullOrEmpty(AllWeapons.First(x => x.Id == id).Id);
        }
    }
}