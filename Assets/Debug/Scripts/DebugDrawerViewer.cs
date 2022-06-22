using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Debug.Scripts
{
    public sealed class DebugDrawerViewer : MonoBehaviour
    {
        [ReadOnly, HideInEditorMode] public DebugDrawer ActiveDrawer;

        public List<DebugDrawer> Drawers { get; } = new();

        private void Start()
        {
            foreach (var drawer in GetComponentsInChildren<DebugDrawer>())
            {
                drawer.AddDrawerViewer(this);
                Drawers.Add(drawer);
            }
        }

        public void CloseAllDrawers(bool withoutActive = false)
        {
            foreach (var drawer in Drawers)
            {
                if (drawer == ActiveDrawer)
                {
                    if (withoutActive) continue;
                    
                    ActiveDrawer = null;
                }

                drawer.Close();
            }
        }
    }
}