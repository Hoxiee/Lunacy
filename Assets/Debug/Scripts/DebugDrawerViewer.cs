using System;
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
            var drawers = GetComponentsInChildren<DebugDrawer>();
            
            if (drawers == null) return;
            
            foreach (var drawer in drawers)
            {
                drawer.AddDrawerViewer(this);
                Drawers.Add(drawer);
            }
        }

        private void Start()
        {
            foreach (var drawer in Drawers)
            {
                drawer.Init();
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