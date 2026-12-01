using UnityEngine;

namespace GameTrac
{
    /// <summary>Génère une ville de démonstration modulaire sans assets externes.</summary>
    public sealed class CityGenerator : MonoBehaviour
    {
        [SerializeField, Min(2)] private int blocksPerSide = 6;
        [SerializeField, Min(60f)] private float blockSize = 82f;
        [SerializeField, Min(8f)] private float roadWidth = 18f;
        [SerializeField] private int randomSeed = 1995;
        [SerializeField] private bool addStreetFurniture = true;

        private void Start() => Generate();

        public void Generate()
        {
            if (transform.childCount > 0) return;
            Random.State previousState = Random.state;
            Random.InitState(randomSeed);
            Material ground = MakeMaterial("City Ground", new Color(0.19f, 0.22f, 0.18f));
            Material asphalt = MakeMaterial("Asphalt", new Color(0.105f, 0.115f, 0.12f));
            Material sidewalk = MakeMaterial("Sidewalk", new Color(0.48f, 0.46f, 0.41f));
            Material roadPaint = MakeMaterial("Road markings", new Color(0.88f, 0.79f, 0.48f));
            Material lampMaterial = MakeMaterial("Street lamp metal", new Color(0.12f, 0.14f, 0.15f));
            Material foliage = MakeMaterial("Tree foliage", new Color(0.12f, 0.28f, 0.16f));
            Material[] buildingMaterials = {
                MakeMaterial("Brick", new Color(0.43f, 0.25f, 0.19f)),
                MakeMaterial("Concrete", new Color(0.57f, 0.56f, 0.51f)),
                MakeMaterial("Office Glass", new Color(0.20f, 0.32f, 0.38f)),
                MakeMaterial("Painted Plaster", new Color(0.68f, 0.58f, 0.42f))
            };

            float citySize = blocksPerSide * blockSize + (blocksPerSide + 1) * roadWidth;
            CreateBox("Ground", new Vector3(0f, -0.6f, 0f), new Vector3(citySize + 100f, 1f, citySize + 100f), ground, false);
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
                CreateLaneDashes(road, citySize, roadPaint, true);
                CreateLaneDashes(road, citySize, roadPaint, false);
                if (addStreetFurniture) CreateStreetFurniture(road, citySize, lampMaterial, foliage, i);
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

        private void CreateLaneDashes(float road, float length, Material paint, bool horizontal)
        {
            // Deux pointillés de séparation par chaussée, à l'échelle d'une rue urbaine.
            for (float along = -length * 0.5f + 6f; along < length * 0.5f; along += 12f)
            for (int lane = -1; lane <= 1; lane += 2)
            {
                Vector3 position = horizontal ? new Vector3(along, 0.012f, road + lane * 4.5f) : new Vector3(road + lane * 4.5f, 0.012f, along);
                Vector3 size = horizontal ? new Vector3(4f, 0.025f, 0.16f) : new Vector3(0.16f, 0.025f, 4f);
                CreateBox("Dashed lane marking", position, size, paint, false);
            }
        }

        private void CreateStreetFurniture(float road, float length, Material metal, Material leaves, int roadIndex)
        {
            for (float along = -length * 0.5f + 16f; along < length * 0.5f; along += 38f)
            {
                // Lampadaires espacés, posés sur le trottoir extérieur.
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 p = new Vector3(along, 0f, road + side * (roadWidth * 0.5f + 2.7f));
                    CreateLamp(p, metal);
                }
                if (roadIndex % 2 == 0 && Mathf.Abs(along) > 24f)
                {
                    Vector3 tree = new Vector3(along, 0f, road + roadWidth * 0.5f + 2.7f);
                    CreateTree(tree, leaves);
                }
            }
        }

        private void CreateLamp(Vector3 position, Material material)
        {
            GameObject pole = CreateBox("Street lamp post", position + Vector3.up * 3f, new Vector3(0.16f, 6f, 0.16f), material, false);
            CreateBox("Street lamp arm", position + new Vector3(0.75f, 5.85f, 0f), new Vector3(1.5f, 0.13f, 0.13f), material, false);
            CreateBox("Street lamp shade", position + new Vector3(1.4f, 5.72f, 0f), new Vector3(0.55f, 0.16f, 0.4f), material, false);
            pole.isStatic = true;
        }

        private void CreateTree(Vector3 position, Material foliage)
        {
            Material trunk = MakeMaterial("Tree trunk", new Color(0.25f, 0.16f, 0.09f));
            GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = "Street tree trunk";
            stem.transform.SetParent(transform, true);
            stem.transform.position = position + Vector3.up * 1.5f;
            stem.transform.localScale = new Vector3(0.35f, 1.5f, 0.35f);
            stem.GetComponent<Renderer>().sharedMaterial = trunk;
            Destroy(stem.GetComponent<Collider>());
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Street tree crown";
            crown.transform.SetParent(transform, true);
            crown.transform.position = position + Vector3.up * 3.8f;
            crown.transform.localScale = new Vector3(3.2f, 3.4f, 3.2f);
            crown.GetComponent<Renderer>().sharedMaterial = foliage;
            Destroy(crown.GetComponent<Collider>());
        }

        private void CreateBlockBuildings(float cx, float cz, float size, Material[] materials)
        {
            float[] positions = { -size * 0.27f, size * 0.27f };
            foreach (float x in positions)
            foreach (float z in positions)
            {
                float width = Random.Range(20f, 29f);
                float depth = Random.Range(20f, 29f);
                float height = Random.Range(12f, 52f);
                Material facade = materials[Random.Range(0, materials.Length)];
                CreateBox("City building", new Vector3(cx + x, height * 0.5f, cz + z), new Vector3(width, height, depth), facade, true);
                // Socle commercial et toiture donnent une silhouette moins uniforme sans multiplier les meshes.
                CreateBox("Shopfront band", new Vector3(cx + x, 2.2f, cz + z), new Vector3(width + 0.15f, 1.3f, depth + 0.15f), materials[Random.Range(0, materials.Length)], false);
                CreateBox("Roof parapet", new Vector3(cx + x, height + 0.45f, cz + z), new Vector3(width + 0.8f, 0.9f, depth + 0.8f), facade, false);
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
            return new Material(shader) { name = name, color = color };
        }
    }
}
