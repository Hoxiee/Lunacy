using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Editor
{
    public static class LunacyHelper
    {
        #region Framerate region
        
        [MenuItem("Lunacy/Framerate/5")]
        public static void Set5FPS()
        {
            Application.targetFrameRate = 5;
        }

        [MenuItem("Lunacy/Framerate/14")]
        public static void Set14FPS()
        {
            Application.targetFrameRate = 14;
        }

        [MenuItem("Lunacy/Framerate/30")]
        public static void Set30FPS()
        {
            Application.targetFrameRate = 30;
        }

        [MenuItem("Lunacy/Framerate/60")]
        public static void Set60FPS()
        {
            Application.targetFrameRate = 60;
        }

        [MenuItem("Lunacy/Framerate/120")]
        public static void Set100FPS()
        {
            Application.targetFrameRate = 120;
        }

        [MenuItem("Lunacy/Framerate/144")]
        public static void Set144FPS()
        {
            Application.targetFrameRate = 144;
        }

        [MenuItem("Lunacy/Framerate/200")]
        public static void Set200FPS()
        {
            Application.targetFrameRate = 200;
        }
        
        [MenuItem("Lunacy/Framerate/Unlimited")]
        public static void SetUnlimitedFPS()
        {
            Application.targetFrameRate = -1;
        }
        
        #endregion
    }
}