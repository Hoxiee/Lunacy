using System.Collections.Generic;
using UnityEngine;

namespace Lunacy.Core.Systems.PostProcessor.ModuleResolver
{
    public sealed class ModuleResolver<TModule> where TModule: class, IModule
    {
        public List<TModule> Modules { get; private set; } = new();

        public TConcrete Resolve<TConcrete>() where TConcrete: class, IModule
        {
            foreach (var module in Modules)
            {
                if (module is TConcrete characterModule)
                {
                    return characterModule;
                }
            }

            return null;
        }

        public void Fetch(GameObject gameObject)
        {
            var module = gameObject.GetComponent<TModule>();
            
            if (module == null) return;

            module.Init();
            Modules.Add(module);
        }

        public void FetchFromChildren(GameObject gameObject)
        {
            foreach (var module in gameObject.GetComponentsInChildren<TModule>())
            {
                if (module == null) continue;
                
                module.Init();
                Modules.Add(module);
            }
        }
    }
}