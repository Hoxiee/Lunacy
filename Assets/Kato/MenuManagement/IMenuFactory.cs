using UnityEngine;

namespace Kato.MenuManagement
{
    public interface IMenuFactory
    {
        public Menu Create(Menu menu, Canvas canvas);
    }
}