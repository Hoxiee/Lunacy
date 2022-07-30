using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    public sealed class DebugDrawerViewer : MonoBehaviour
    {
        [ReadOnly, HideInEditorMode] public DebugDrawer ActiveDrawer;

        [field: SerializeField] public List<DebugDrawer> Drawers { get; private set; }
        
        public void AddDrawer(DebugDrawer drawer)
        {
            Drawers.Add(drawer);
        }

        public void RemoveDrawer(DebugDrawer drawer)
        {
            drawer.Close();
            Drawers.Remove(drawer);
        }

        public void CloseAllWithoutActive()
        {
            foreach (var drawer in Drawers)
            {
                if (drawer == ActiveDrawer) continue;

                drawer.Close();
            }
        }

        public void CloseAll()
        {
            foreach (var drawer in Drawers)
            {
                if (drawer == ActiveDrawer) ActiveDrawer = null;

                drawer.Close();
            }
        }
    }
}