using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Debug.Scripts
{
    public sealed class DebugDrawerViewer : MonoBehaviour
    {
        [ReadOnly, HideInEditorMode] public DebugDrawer ActiveDrawer;

        public List<DebugDrawer> Drawers { get; } = new();

        private void Awake()
        {
            foreach (var drawer in GetComponentsInChildren<DebugDrawer>())
            {
                drawer.AddDrawerViewer(this);
                Drawers.Add(drawer);
            }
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