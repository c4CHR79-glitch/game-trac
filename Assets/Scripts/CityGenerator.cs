using UnityEngine;

namespace GameTrac
{
    /// <summary>Génère une petite ville de démonstration sans assets externes.</summary>
    public sealed class CityGenerator : MonoBehaviour
    {
        [SerializeField, Min(2)] private int blocksPerSide = 6;
        [SerializeField, Min(60f)] private float blockSize = 82f;
        [SerializeField, Min(8f)] private float roadWidth = 18f;
        [SerializeField] private int randomSeed = 1995;

        private void Start() => Generate();

        public void Generate()
        {
            if (transform.childCount > 0) return;
            Random.State previousState = Random.state;
            Random.InitState(randomSeed);
            Material ground = MakeMaterial("City Ground", new Color(0.20f, 0.23f, 0.20f));
            Material asphalt = MakeMaterial("Asphalt", new Color(0.12f, 0.13f, 0.14f));
            Material sidewalk = MakeMaterial("Sidewalk", new Color(0.48f, 0.47f, 0.43f));
            Material[] buildingMaterials = {
                MakeMaterial("Brick", new Color(0.43f, 0.25f, 0.19f)),
                MakeMaterial("Concrete", new Color(0.57f, 0.56f, 0.51f)),
                MakeMaterial("Office Glass", new Color(0.20f, 0.32f, 0.38f)),
                MakeMaterial("Painted Plaster", new Color(0.68f, 0.58f, 0.42f))
            };

            float citySize = blocksPerSide * blockSize + (blocksPerSide + 1) * roadWidth;
            CreateBox("Ground", new Vector3(0f, -0.6f, 0f), new Vector3(citySize + 80f, 1f, citySize + 80f), ground, false);
            float firstRoad = -citySize * 0.5f + roadWidth * 0.5f;
            for (int i = 0; i <= blocksPerSide; i++)
            {
                float road = firstRoad + i * (blockSize + roadWidth);
                CreateBox("Street X", new Vector3(0f, -0.08f, road), new Vector3(citySize, 0.15f, roadWidth), asphalt, false);
                CreateBox("Street Z", new Vector3(road, -0.08f, 0f), new Vector3(roadWidth, 0.15f, citySize), asphalt, false);
                CreateBox("Sidewalk X north", new Vector3(0f, 0.02f, road + roadWidth * 0.5f + 1.5f), new Vector3(citySize, 0.25f, 3f), sidewalk, false);
                CreateBox("Sidewalk X south", new Vector3(0f, 0.02f, road - roadWidth * 0.5f - 1.5f), new Vector3(citySize, 0.25f, 3f), sidewalk, false);
                CreateBox("Sidewalk Z east", new Vector3(road + roadWidth * 0.5f + 1.5f, 0.02f, 0f), new Vector3(3f, 0.25f, citySize), sidewalk, false);
                CreateBox("Sidewalk Z west", new Vector3(road - roadWidth * 0.5f - 1.5f, 0.02f, 0f), new Vector3(3f, 0.25f, citySize), sidewalk, false);
            }

            for (int x = 0; x < blocksPerSide; x++)
            for (int z = 0; z < blocksPerSide; z++)
            {
                float centerX = firstRoad + roadWidth * 0.5f + blockSize * 0.5f + x * (blockSize + roadWidth);
                float centerZ = firstRoad + roadWidth * 0.5f + blockSize * 0.5f + z * (blockSize + roadWidth);
                CreateBlockBuildings(centerX, centerZ, blockSize, buildingMaterials);
            }
            Random.state = previousState;
        }

        private void CreateBlockBuildings(float cx, float cz, float size, Material[] materials)
        {
            // Deux bâtiments par côté laissent des espaces ouverts et des cours dans chaque pâté de maisons.
            float[] positions = { -size * 0.27f, size * 0.27f };
            foreach (float x in positions)
            foreach (float z in positions)
            {
                float width = Random.Range(20f, 29f);
                float depth = Random.Range(20f, 29f);
                float height = Random.Range(12f, 52f);
                var building = CreateBox("City building", new Vector3(cx + x, height * 0.5f, cz + z), new Vector3(width, height, depth), materials[Random.Range(0, materials.Length)], true);
                building.transform.SetParent(transform, true);
            }
        }

        private GameObject CreateBox(string name, Vector3 position, Vector3 scale, Material material, bool collider)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetParent(transform, true);
            item.transform.position = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider) Destroy(item.GetComponent<Collider>());
            return item;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) { name = name, color = color };
            return material;
        }
    }
}
