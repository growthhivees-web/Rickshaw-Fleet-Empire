using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RickshawFleetEmpire
{
    /// <summary>
    /// Unity mein project kholne ke baad chalao: RickshawFleet > Setup URP + Materials.
    /// URP asset + renderer data banata hai (MSAA 4x, soft shadows, bright ambient),
    /// usko Graphics Settings mein lagata hai, aur 8 palette materials banata hai
    /// (GRAPHICS-GUIDE.md ke hex codes ke mutabiq). Hero rickshaw ka placeholder
    /// is se nahi banta — woh RickshawBuilder.cs se banta hai.
    /// </summary>
    public static class URPSetup
    {
        [MenuItem("RickshawFleet/Setup URP + Materials")]
        public static void SetupURPAndMaterials()
        {
            var urp = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
            urp.msaaSampleCount = 4;
            urp.renderScale = 1f;
            urp.supportsHDR = false;
            urp.supportsMainLightShadows = true;
            urp.shadowDistance = 50f;
            AssetDatabase.CreateAsset(urp, "Assets/Settings/RickshawURP.asset");

            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, "Assets/Settings/RickshawRenderer.asset");

            GraphicsSettings.renderPipelineAsset = urp;
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 50f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.95f, 0.93f, 0.88f);

            CreateMaterial("FloorCream", new Color(0.961f, 0.902f, 0.784f));
            CreateMaterial("WallBlue", new Color(0.231f, 0.357f, 0.859f));
            CreateMaterial("RoadDark", new Color(0.18f, 0.18f, 0.2f));
            CreateMaterial("GrassGreen", new Color(0.35f, 0.78f, 0.4f));
            CreateMaterial("RickshawYellow", new Color(1f, 0.761f, 0f));
            CreateMaterial("RickshawGreen", new Color(0.18f, 0.8f, 0.443f));
            CreateMaterial("WoodBrown", new Color(0.62f, 0.42f, 0.22f));
            CreateMaterial("CashGreen", new Color(0.2f, 0.65f, 0.32f));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("RickshawFleet: URP + 8 palette materials tayyar hain.");
        }

        private static void CreateMaterial(string matName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);
            AssetDatabase.CreateAsset(mat, "Assets/Art/Materials/" + matName + ".mat");
        }
    }
}
