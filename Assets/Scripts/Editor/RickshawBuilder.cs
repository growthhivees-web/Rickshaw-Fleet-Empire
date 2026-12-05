using UnityEditor;
using UnityEngine;

namespace RickshawFleetEmpire
{
    public static class RickshawBuilder
    {
        [MenuItem("RickshawFleet/Build Placeholder Rickshaw")]
        public static void BuildPlaceholderRickshaw()
        {
            GameObject root = new GameObject("RickshawPlaceholder");

            Material yellow = Mat(new Color(1f, 0.82f, 0.1f));
            Material green = Mat(new Color(0.1f, 0.6f, 0.25f));
            Material dark = Mat(new Color(0.15f, 0.15f, 0.15f));
            Material chrome = Mat(new Color(0.8f, 0.8f, 0.85f));
            Material lightMat = Mat(new Color(1f, 0.95f, 0.6f));

            // Body (peela)
            AddBox(root, "Body", new Vector3(0f, 0.7f, 0f), new Vector3(1.2f, 0.6f, 2f), yellow);

            // Canopy (hara) + 4 posts
            AddBox(root, "Canopy", new Vector3(0f, 1.4f, -0.3f), new Vector3(1.3f, 0.1f, 1.5f), green);
            AddBox(root, "CanopyPost_FL", new Vector3(-0.55f, 1.1f, 0.35f), new Vector3(0.08f, 0.6f, 0.08f), dark);
            AddBox(root, "CanopyPost_FR", new Vector3(0.55f, 1.1f, 0.35f), new Vector3(0.08f, 0.6f, 0.08f), dark);
            AddBox(root, "CanopyPost_RL", new Vector3(-0.55f, 1.1f, -0.95f), new Vector3(0.08f, 0.6f, 0.08f), dark);
            AddBox(root, "CanopyPost_RR", new Vector3(0.55f, 1.1f, -0.95f), new Vector3(0.08f, 0.6f, 0.08f), dark);

            // 3 wheels (cylinder, axle along X)
            AddWheel(root, "Wheel_Front", new Vector3(0f, 0.3f, 1.05f), dark);
            AddWheel(root, "Wheel_RearL", new Vector3(-0.62f, 0.3f, -0.7f), dark);
            AddWheel(root, "Wheel_RearR", new Vector3(0.62f, 0.3f, -0.7f), dark);

            // Seat + back
            AddBox(root, "Seat", new Vector3(0f, 0.98f, -0.55f), new Vector3(1f, 0.15f, 0.6f), dark);
            AddBox(root, "SeatBack", new Vector3(0f, 1.15f, -0.85f), new Vector3(1f, 0.4f, 0.1f), dark);

            // Handle bar
            GameObject handle = AddCylinder(root, "Handle", new Vector3(0f, 0.95f, 1f), new Vector3(0.08f, 0.5f, 0.08f), chrome);
            handle.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            // Headlight
            GameObject headlight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            headlight.name = "Headlight";
            headlight.transform.SetParent(root.transform);
            headlight.transform.localPosition = new Vector3(0f, 0.75f, 1.05f);
            headlight.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
            headlight.GetComponent<Renderer>().sharedMaterial = lightMat;

            const string prefabPath = "Assets/Prefabs/RickshawPlaceholder.prefab";
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.Refresh();
            Debug.Log("RickshawFleet: Placeholder rickshaw saved to " + prefabPath);
        }

        private static GameObject AddBox(GameObject parent, string boxName, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = boxName;
            go.transform.SetParent(parent.transform);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject AddCylinder(GameObject parent, string cylName, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = cylName;
            go.transform.SetParent(parent.transform);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject AddWheel(GameObject parent, string wheelName, Vector3 pos, Material mat)
        {
            GameObject wheel = AddCylinder(parent, wheelName, pos, new Vector3(0.6f, 0.15f, 0.6f), mat);
            wheel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            return wheel;
        }

        private static Material Mat(Color color)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }
    }
}
