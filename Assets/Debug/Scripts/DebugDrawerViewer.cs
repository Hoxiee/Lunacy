using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Debug.Scripts
{
    public sealed class DebugDrawerViewer : MonoBehaviour
    {
        [ReadOnly, HideInEditorMode] public DebugDrawer ActiveDrawer;
        
        private readonly List<DebugDrawer> _drawers = new();
        
        private void Start()
        {
            foreach (var drawer in GetComponentsInChildren<DebugDrawer>())
            {
                drawer.AddDrawerViewer(this);
                _drawers.Add(drawer);
            }
        }

        public void CloseAllDrawers(bool withoutActive = false)
        {
            foreach (var drawer in _drawers)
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