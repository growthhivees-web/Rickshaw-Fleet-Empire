using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RickshawFleetEmpire
{
    public static class SceneBuilder
    {
        [MenuItem("RickshawFleet/Build Main Scene")]
        public static void BuildMainScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyGameObjects, NewSceneMode.Single);

            // Isometric camera, 45 degrees
            GameObject camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(18f, 18f, 18f);
            cam.transform.rotation = Quaternion.Euler(45f, 45f, 0f);
            cam.orthographic = true;
            cam.orthographicSize = 14f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.85f, 0.92f, 0.98f);
            camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";

            // Warm directional light
            GameObject sunGo = new GameObject("Sun");
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.88f, 0.66f);
            sun.intensity = 1.2f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Cream floor #F5E6C8 (60 x 60)
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(6f, 1f, 6f);
            floor.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.961f, 0.902f, 0.784f));

            // 3 route zones
            CreateZone("RouteZone_BadaBazaar", new Vector3(-14f, 0.02f, -10f), new Color(0.95f, 0.55f, 0.15f));
            CreateZone("RouteZone_University", new Vector3(12f, 0.02f, -12f), new Color(0.2f, 0.5f, 0.9f));
            CreateZone("RouteZone_Airport", new Vector3(0f, 0.02f, 14f), new Color(0.25f, 0.75f, 0.35f));

            // Garage hub
            GameObject garage = GameObject.CreatePrimitive(PrimitiveType.Cube);
            garage.name = "GarageHub";
            garage.transform.position = new Vector3(-8f, 1.5f, 8f);
            garage.transform.localScale = new Vector3(8f, 3f, 6f);
            garage.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.75f, 0.3f, 0.25f));

            // Rickshaw stand
            GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stand.name = "RickshawStand";
            stand.transform.position = new Vector3(6f, 0.25f, 6f);
            stand.transform.localScale = new Vector3(3f, 0.5f, 3f);
            stand.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.5f, 0.5f, 0.55f));

            // Cash pads (gold)
            CreateCashPad("CashPad_Bazaar", new Vector3(-14f, 0.07f, -6.5f));
            CreateCashPad("CashPad_University", new Vector3(12f, 0.07f, -8.5f));
            CreateCashPad("CashPad_Airport", new Vector3(0f, 0.07f, 10.5f));

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene.unity");
            AssetDatabase.Refresh();
            Debug.Log("RickshawFleet: Main Scene built and saved to Assets/Scenes/MainScene.unity");
        }

        private static void CreateZone(string zoneName, Vector3 pos, Color color)
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Plane);
            zone.name = zoneName;
            zone.transform.position = pos;
            zone.transform.localScale = new Vector3(0.8f, 1f, 0.6f);
            zone.GetComponent<Renderer>().sharedMaterial = Mat(color);
        }

        private static void CreateCashPad(string padName, Vector3 pos)
        {
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = padName;
            pad.transform.position = pos;
            pad.transform.localScale = new Vector3(1.4f, 0.12f, 1.4f);
            pad.GetComponent<Renderer>().sharedMaterial = Mat(new Color(1f, 0.84f, 0.2f));
        }

        private static Material Mat(Color color)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }
    }
}
