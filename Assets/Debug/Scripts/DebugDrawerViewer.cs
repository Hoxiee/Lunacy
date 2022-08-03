using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LunacyDebug.Debug.Scripts
{
    public sealed class DebugDrawerViewer : MonoBehaviour
    {
        [SerializeField] private bool _fetchOnStart;

        [ReadOnly, HideInEditorMode] public DebugDrawer ActiveDrawer;
        
        [field: ShowInInspector, ReadOnly] public List<DebugDrawer> Drawers { get; private set; }

        private void Start()
        {
            if (_fetchOnStart) Drawers = GetComponentsInChildren<DebugDrawer>().ToList();
        }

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
        
#if UNITY_EDITOR
        [Button(ButtonSizes.Large, Name = "Fetch Drawers")]
        private void Button_FetchDrawers()
        {
            Drawers = GetComponentsInChildren<DebugDrawer>().ToList();
        }
#endif
    }
}