using System;
using System.Globalization;
using Alta;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DyeingAPI
{
    internal static class Plat
    {
        static readonly string[] Tints = { "_ColorA", "_Color", "_Color1", "_Color2" };

        internal const string Build = "Quest";

        internal static Material Clone(Material original)
        {
            if (original == null)
                throw new InvalidOperationException("the base material has no look to copy");
            Object copy = Object.Instantiate((Object)original);
            Material material = copy == null ? null : copy.TryCast<Material>();
            if (material == null)
                throw new InvalidOperationException("the game would not copy the look " + original.name);
            material.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            return material;
        }

        internal static PhysicalMaterial Find(uint hash)
        {
            HashedGeneralValue<PhysicalMaterial>.CheckItems();
            Il2CppSystem.Collections.Generic.Dictionary<uint, PhysicalMaterial> items = HashedGeneralValue<PhysicalMaterial>.items;
            return items != null && items.ContainsKey(hash) ? items[hash] : null;
        }

        internal static string Look(PhysicalMaterial material)
        {
            Material a = material.GetMaterial(PhysicalMaterialChannel.A);
            Material b = material.GetMaterial(PhysicalMaterialChannel.B);
            string text = "A " + Describe(a);
            if (!Same(a, b))
                text += ", B " + Describe(b);
            return text;
        }

        static bool Same(Material a, Material b)
        {
            if (a == null || b == null)
                return a == null && b == null;
            return a.GetInstanceID() == b.GetInstanceID();
        }

        static string Describe(Material material)
        {
            if (material == null)
                return "none";
            string text = material.name;
            foreach (string tint in Tints)
            {
                if (!material.HasProperty(tint))
                    continue;
                Vector4 v = material.GetVector(tint);
                text += " " + tint + " (" + F(v.x) + " " + F(v.y) + " " + F(v.z) + ")";
            }
            return text;
        }

        static string F(float value)
        {
            return value.ToString("0.000", CultureInfo.InvariantCulture);
        }
    }
}
