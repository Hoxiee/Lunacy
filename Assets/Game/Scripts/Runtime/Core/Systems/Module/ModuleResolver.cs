using System.Collections.Generic;
using UnityEngine;

namespace Lunacy.Core.Systems.Module
{
    public sealed class ModuleResolver<TModule> where TModule: class, IModule
    {
        public List<IModule> Modules { get; private set; }

        public ModuleResolver()
        {
        }

        public ModuleResolver(GameObject gameObject)
        {
            FetchFromChildren(gameObject);
        }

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

        private void FetchFromChildren(GameObject gameObject)
        {
            foreach (var module in gameObject.GetComponentsInChildren<TModule>())
            {
                module.Init();
                Modules.Add(module);
            }
        }
    }
}