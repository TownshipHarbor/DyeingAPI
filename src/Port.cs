using System;
using MateriaLib;
using MelonLoader;

namespace DyeingAPI
{
    internal static class Port
    {
        internal const string Version = "1.0.0";

        internal const string Release = "v8";

        internal static readonly uint[] Materials = { 10201u, 10202u, 10203u };

        static MelonLogger.Instance log;

        internal static bool Init(MelonLogger.Instance logger)
        {
            log = logger;
            log.Msg(Plat.Build + " build of CGNik's DyeingAPI " + Release + ", player side only: the server does the dyeing");
            MateriaLib.Main.PostSetupIngots += Check;
            return true;
        }

        internal static void Each(Action action, string eventName)
        {
            if (action == null)
                return;
            foreach (Delegate subscriber in action.GetInvocationList())
            {
                try
                {
                    ((Action)subscriber)();
                }
                catch (Exception e)
                {
                    log.Error(eventName + " subscriber " + subscriber.Method.DeclaringType + "." + subscriber.Method.Name + " failed, going on with the others: " + e);
                }
            }
        }

        static void Check()
        {
            int found = 0;
            foreach (uint hash in Materials)
            {
                PhysicalMaterial material = Plat.Find(hash);
                if (material == null)
                {
                    log.Error("material " + hash + " is not in the game's material list");
                    continue;
                }
                found++;
                log.Msg("material " + hash + " " + material.name + ": " + Plat.Look(material));
            }
            log.Msg(found + " of " + Materials.Length + " colorless materials are in the game's list, " + DyeRecipe.Count + " dye recipes known");
        }
    }
}
