using System;
using System.Collections.Generic;
using SRDebugger;

namespace LunacyDebug.Debug.Scripts.SROptions.Base
{
    // ReSharper disable once InconsistentNaming
    public abstract class SROption
    {
        protected List<OptionDefinition> Options { get; } = new();

        public SROption Install()
        {
            foreach (var option in Options)
            {
                SRDebug.Instance.AddOption(option);
            }
            
            return this;
        }

        public SROption Uninstall()
        {
            foreach (var option in Options)
            {
                SRDebug.Instance.RemoveOption(option);
            }

            return this;
        }

        public void Install(OptionDefinition option)
        {
            SRDebug.Instance.AddOption(option);
        }

        public void Uninstall(OptionDefinition option)
        {
            SRDebug.Instance.RemoveOption(option);
        }

        protected void AddMethodOption(string name, Action callback, string category = "Default",
            int sortPriority = 0)
        {
            Options.Add(OptionDefinition.FromMethod(name, callback, category, sortPriority));
        }

        protected void AddVarOption<T>(string name, Func<T> getter, Action<T> setter = null, string category = "Default",
            int sortPriority = 0)
        {
            Options.Add(OptionDefinition.Create(name, getter, setter, category, sortPriority));
        }
    }
}