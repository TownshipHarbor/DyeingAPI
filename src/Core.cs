using System;
using System.Collections.Generic;
using Alta.Liquid;
using MateriaLib;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(DyeingAPI.Core), "DyeingAPI", DyeingAPI.Port.Version, "CGNik, ported by Shadow", null)]
[assembly: MelonGame("Alta", "Att_Quest")]
[assembly: MelonAdditionalDependencies("MateriaLib-Quest")]

namespace DyeingAPI
{
    public class DyeRecipe
    {
        static readonly Dictionary<uint, DyeRecipe> items = new Dictionary<uint, DyeRecipe>();

        public static IEnumerable<DyeRecipe> All { get { return items.Values; } }

        public static int Count { get { return items.Count; } }

        public static DyeRecipe Get(uint hash)
        {
            DyeRecipe recipe;
            return items.TryGetValue(hash, out recipe) ? recipe : null;
        }

        public void Initialize(string name, int hash, List<uint> inputPrefabs, List<uint> inputMaterials, bool excludeInputMaterials, List<uint> liquids, uint outputMaterial, List<Color> liquidColors, float hueTolerance = 15f, float saturationTolerance = 0.15f, float valueTolerance = 0.15f, List<uint> liquidBlacklist = null, bool bypassGlobalLiquidBlacklist = false)
        {
            this.name = name;
            this.hash = hash;
            this.inputPrefabs = inputPrefabs;
            this.inputMaterials = inputMaterials;
            this.excludeInputMaterials = excludeInputMaterials;
            this.liquids = liquids;
            this.outputMaterial = outputMaterial;

            if (liquidColors != null)
            {
                this.liquidColors = liquidColors;
            }
            this.hueTolerance = hueTolerance;
            this.saturationTolerance = saturationTolerance;
            this.valueTolerance = valueTolerance;
            if (liquidBlacklist != null)
            {
                this.liquidBlacklist = liquidBlacklist;
            }
            this.bypassGlobalLiquidBlacklist = bypassGlobalLiquidBlacklist;

            this.Register();
        }

        public static DyeRecipe Create(string name, int hash, List<uint> inputPrefabs, List<uint> inputMaterials, bool excludeInputMaterials, List<uint> liquids, uint outputMaterial, List<Color> liquidColors = null, float hueTolerance = 15f, float saturationTolerance = 0.15f, float valueTolerance = 0.15f, List<uint> liquidBlacklist = null, bool bypassGlobalLiquidBlacklist = false)
        {
            DyeRecipe dyeRecipe = new DyeRecipe();
            dyeRecipe.Initialize(name, hash, inputPrefabs, inputMaterials, excludeInputMaterials, liquids, outputMaterial, liquidColors, hueTolerance, saturationTolerance, valueTolerance, liquidBlacklist, bypassGlobalLiquidBlacklist);
            return dyeRecipe;
        }

        public string name;
        public int hash;
        public List<uint> inputPrefabs;
        public List<uint> inputMaterials;
        public bool excludeInputMaterials;
        public List<uint> liquids;
        public uint outputMaterial;
        public List<Color> liquidColors = new List<Color>();
        public float hueTolerance = 15f;
        public float saturationTolerance = 0.15f;
        public float valueTolerance = 0.15f;
        public List<uint> liquidBlacklist = new List<uint>();
        public bool bypassGlobalLiquidBlacklist = false;

        public uint Hash { get { return (uint)hash; } }

        private const float MinChromaForHue = 0.1f;
        private const float MinValueForSaturation = 0.1f;

        public static List<uint> globalLiquidBlacklist = new List<uint> { 44872u };

        public static DyeRecipe GetValidDyeRecipe(uint prefab, uint material, uint liquidDefinition, LiquidData liquidData)
        {
            DyeRecipe closestColorRecipe = null;
            float closestScore = float.MaxValue;

            foreach (DyeRecipe dyeRecipe in DyeRecipe.All)
            {
                if (!dyeRecipe.inputPrefabs.Contains(prefab)) { continue; }
                if (dyeRecipe.excludeInputMaterials ? dyeRecipe.inputMaterials.Contains(material) : !dyeRecipe.inputMaterials.Contains(material)) { continue; }
                if (liquidDefinition != 0u)
                {
                    if (dyeRecipe.liquids.Contains(liquidDefinition))
                    {
                        return dyeRecipe;
                    }
                    else if (dyeRecipe.liquidBlacklist.Contains(liquidDefinition)
                        || (DyeRecipe.globalLiquidBlacklist.Contains(liquidDefinition) && !dyeRecipe.bypassGlobalLiquidBlacklist))
                    {
                        continue;
                    }
                }
                if (liquidData == null) { continue; }
                if (liquidData.LiquidVisual == null) { continue; }

                foreach (Color color in dyeRecipe.liquidColors)
                {
                    float score = ColorMatchScore(liquidData.TintedLiquidColor, color, dyeRecipe);
                    if (score >= 0f && score < closestScore)
                    {
                        closestScore = score;
                        closestColorRecipe = dyeRecipe;
                    }
                }
            }

            return closestColorRecipe;
        }

        private static float ColorMatchScore(Color liquid, Color target, DyeRecipe dyeRecipe)
        {
            Color.RGBToHSV(liquid, out float liquidHue, out float liquidSaturation, out float liquidValue);
            Color.RGBToHSV(target, out float targetHue, out float targetSaturation, out float targetValue);

            float valueDiff = Mathf.Abs(liquidValue - targetValue);
            if (valueDiff > dyeRecipe.valueTolerance) { return -1f; }
            float score = Normalized(valueDiff, dyeRecipe.valueTolerance);

            if (liquidValue > -MinValueForSaturation && targetValue >= MinValueForSaturation)
            {
                float saturationDiff = Mathf.Abs(liquidSaturation - targetSaturation);
                if (saturationDiff > dyeRecipe.saturationTolerance) { return -1f; }
                score += Normalized(saturationDiff, dyeRecipe.saturationTolerance);

                if (liquidSaturation >= MinChromaForHue && targetSaturation >= MinChromaForHue)
                {
                    float hueDiff = Mathf.Abs(liquidHue - targetHue);
                    if (hueDiff > 0.5f) { hueDiff = 1f - hueDiff; }
                    float hueTolerance = dyeRecipe.hueTolerance / 360f;
                    if (hueDiff > hueTolerance) { return -1f; }
                    score += Normalized(hueDiff, hueTolerance);
                }
            }
            return score;
        }

        private static float Normalized(float diff, float tolerance)
        {
            if (tolerance <= 0f) { return 0f; }
            float ratio = diff / tolerance;
            return ratio * ratio;
        }

        public void Register()
        {
            items.Add(this.Hash, this);
        }
    }

    public class Core : MelonMod
    {
        public static event Action PreSetUpDyeRecipes = () => { };
        public static event Action SetUpDyeRecipes = () => { };
        public static event Action PostSetUpDyeRecipes = () => { };

        public static List<uint> leatherPrefabHashes = new List<uint> { 23206u, 47760u, 63204u };
        public static List<uint> canvasPrefabHashes = new List<uint> { 34570u };
        public static List<uint> ropePrefabHashes = new List<uint> { 43836u };

        public override void OnInitializeMelon()
        {
            if (!Port.Init(LoggerInstance))
                return;
            LoggerInstance.Msg("Initialized.");

            MateriaLib.Main.SetupMaterial += SetupMaterial;
            MateriaLib.Main.PostSetupMaterial += PostSetupMaterial;
            SetUpDyeRecipes += SetUpColorlessDyeRecipes;
        }

        private void SetupMaterial()
        {
            LibMaterial libMaterial_leather = new LibMaterial("Colorless Leather", 10201, LibMaterial.MaterialType.leather);
            LibMaterial.NewMaterials.Add(libMaterial_leather);
            libMaterial_leather.Configure(new MaterialConfig { });
            Material material_leather = Plat.Clone(libMaterial_leather.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));
            material_leather.name = "Colorless Leather";
            material_leather.SetVector("_Color", new Vector4(0.3f, 0.3f, 0.3f, 1f));
            material_leather.SetVector("_Color1", new Vector4(0.5f, 0.5f, 0.5f, 1f));
            material_leather.SetVector("_Color2", new Vector4(0.7f, 0.7f, 0.7f, 1f));
            libMaterial_leather.ReplaceAllMaterials(material_leather);

            LibMaterial libMaterial_canvas = new LibMaterial("Colorless Canvas", 10202, LibMaterial.MaterialType.canvas);
            LibMaterial.NewMaterials.Add(libMaterial_canvas);
            libMaterial_canvas.Configure(new MaterialConfig { });
            Material worn = Plat.Clone(libMaterial_canvas.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));
            Material cutout = Plat.Clone(libMaterial_canvas.physicalMaterial.GetMaterial(PhysicalMaterialChannel.B));
            worn.name = "Colorless Canvas Worn";
            cutout.name = "Colorless Canvas Cutout";
            worn.SetVector("_ColorA", new Vector4(0.5f, 0.5f, 0.5f, 1f));
            worn.SetVector("_Color", new Vector4(0.55f, 0.55f, 0.55f, 1f));
            cutout.SetVector("_ColorA", new Vector4(0.5f, 0.5f, 0.5f, 1f));
            cutout.SetVector("_Color", new Vector4(0.6f, 0.6f, 0.6f, 1f));
            libMaterial_canvas.ReplaceAllMaterials(worn, cutout);

            LibMaterial libMaterial_rope = new LibMaterial("Colorless Rope", 10203, LibMaterial.MaterialType.rope);
            LibMaterial.NewMaterials.Add(libMaterial_rope);
            libMaterial_rope.Configure(new MaterialConfig { });
            Material material_rope = Plat.Clone(libMaterial_rope.physicalMaterial.GetMaterial(PhysicalMaterialChannel.A));
            material_rope.name = "Colorless Rope";
            material_rope.SetVector("_ColorA", new Vector4(0.3f, 0.3f, 0.3f, 1f));
            material_rope.SetVector("_Color", new Vector4(0.5f, 0.5f, 0.5f, 1f));
            libMaterial_rope.ReplaceAllMaterials(material_rope);
        }

        private void PostSetupMaterial()
        {
            Port.Each(PreSetUpDyeRecipes, "PreSetUpDyeRecipes");

            Port.Each(SetUpDyeRecipes, "SetUpDyeRecipes");

            Port.Each(PostSetUpDyeRecipes, "PostSetUpDyeRecipes");
        }

        private void SetUpColorlessDyeRecipes()
        {
            DyeRecipe.Create(
                "Colorless Leather Recipe",
                1,
                leatherPrefabHashes,
                new List<uint> { 10201u },
                true,
                new List<uint> { 44872u },
                10201u,
                bypassGlobalLiquidBlacklist: true
            );

            DyeRecipe.Create(
                "Colorless Canvas Recipe",
                2,
                canvasPrefabHashes,
                new List<uint> { 10202u },
                true,
                new List<uint> { 44872u },
                10202u,
                bypassGlobalLiquidBlacklist: true
            );

            DyeRecipe.Create(
                "Colorless Rope Recipe",
                3,
                ropePrefabHashes,
                new List<uint> { 10203u },
                true,
                new List<uint> { 44872u },
                10203u,
                bypassGlobalLiquidBlacklist: true
            );
        }
    }
}
