using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NeonDreams.World
{
    /// <summary>
    /// Procedural world generation system for Neo-Eden
    /// </summary>
    public class WorldGenerator : MonoBehaviour
    {
        #region Settings
        [Header("World Settings")]
        [SerializeField] private int worldWidth = 200;
        [SerializeField] private int worldHeight = 200;
        [SerializeField] private float tileSize = 10f;
        
        [Header("District Settings")]
        [SerializeField] private int districtCount = 8;
        [SerializeField] private float districtSize = 50f;
        
        [Header("Building Settings")]
        [SerializeField] private int maxBuildingsPerDistrict = 100;
        [SerializeField] private float minBuildingHeight = 10f;
        [SerializeField] private float maxBuildingHeight = 100f;
        [SerializeField] private float buildingDensity = 0.3f;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject[] buildingPrefabs;
        [SerializeField] private GameObject[] roadPrefabs;
        [SerializeField] private GameObject[] propPrefabs;
        [SerializeField] private Material[] districtMaterials;
        
        [Header("Optimization")]
        [SerializeField] private int chunkSize = 16;
        [SerializeField] private int viewDistance = 5;
        
        #endregion
        
        #region Private Variables
        private Dictionary<Vector2Int, Chunk> chunks = new Dictionary<Vector2Int, Chunk>();
        private List<District> districts = new List<District>();
        private Queue<Chunk> chunkPool = new Queue<Chunk>();
        
        // District definitions
        private struct District
        {
            public string name;
            public Vector2 position;
            public float radius;
            public DistrictType type;
            public Color color;
            public List<Vector2Int> tiles;
        }
        
        private enum DistrictType
        {
            Corporate,
            Undercity,
            Waterfront,
            Entertainment,
            Sprawl,
            TechDistrict,
            Industrial,
            Park
        }
        
        #endregion
        
        #region Unity Methods
        private void Start()
        {
            InitializeDistricts();
            GenerateWorld();
            StartCoroutine(ChunkLoadingRoutine());
        }
        
        private void Update()
        {
            UpdateChunks();
        }
        
        #endregion
        
        #region World Generation
        private void InitializeDistricts()
        {
            districts.Add(new District
            {
                name = "Corporate Sector",
                position = new Vector2(0, 0),
                radius = 60f,
                type = DistrictType.Corporate,
                color = new Color(0, 1, 1),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "The Undercity",
                position = new Vector2(-80, -80),
                radius = 50f,
                type = DistrictType.Undercity,
                color = new Color(1, 0.4f, 0),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "The Waterfront",
                position = new Vector2(80, -80),
                radius = 50f,
                type = DistrictType.Waterfront,
                color = new Color(0.2f, 1, 0.1f),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "Entertainment District",
                position = new Vector2(80, 80),
                radius = 45f,
                type = DistrictType.Entertainment,
                color = new Color(1, 0, 1),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "The Sprawl",
                position = new Vector2(-80, 80),
                radius = 55f,
                type = DistrictType.Sprawl,
                color = new Color(0.7f, 0.7f, 0.7f),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "Tech District",
                position = new Vector2(0, 80),
                radius = 40f,
                type = DistrictType.TechDistrict,
                color = new Color(0, 1, 0.5f),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "Industrial Zone",
                position = new Vector2(0, -80),
                radius = 45f,
                type = DistrictType.Industrial,
                color = new Color(0.3f, 0.3f, 0.35f),
                tiles = new List<Vector2Int>()
            });
            
            districts.Add(new District
            {
                name = "Neo Eden Park",
                position = new Vector2(-80, 0),
                radius = 35f,
                type = DistrictType.Park,
                color = new Color(0.2f, 0.6f, 0.2f),
                tiles = new List<Vector2Int>()
            });
        }
        
        private void GenerateWorld()
        {
            // Generate chunks around origin
            for (int x = -viewDistance; x <= viewDistance; x++)
            {
                for (int z = -viewDistance; z <= viewDistance; z++)
                {
                    Vector2Int chunkPos = new Vector2Int(x, z);
                    CreateChunk(chunkPos);
                }
            }
        }
        
        private void CreateChunk(Vector2Int position)
        {
            if (chunks.ContainsKey(position)) return;
            
            GameObject chunkObj = new GameObject($"Chunk_{position.x}_{position.y}");
            chunkObj.transform.parent = transform;
            chunkObj.transform.position = new Vector3(position.x * chunkSize * tileSize, 0, position.y * chunkSize * tileSize);
            
            Chunk chunk = chunkObj.AddComponent<Chunk>();
            chunk.Initialize(position, chunkSize, tileSize, districts);
            chunks.Add(position, chunk);
        }
        
        private void UpdateChunks()
        {
            // Get player chunk position (would come from player)
            // For now, center on origin
            Vector2Int playerChunk = new Vector2Int(0, 0);
            
            // Load nearby chunks
            for (int x = playerChunk.x - viewDistance; x <= playerChunk.x + viewDistance; x++)
            {
                for (int z = playerChunk.y - viewDistance; z <= playerChunk.y + viewDistance; z++)
                {
                    Vector2Int chunkPos = new Vector2Int(x, z);
                    if (!chunks.ContainsKey(chunkPos))
                    {
                        CreateChunk(chunkPos);
                    }
                }
            }
            
            // Unload far chunks
            List<Vector2Int> toRemove = new List<Vector2Int>();
            foreach (var chunk in chunks)
            {
                int dist = Mathf.Max(Mathf.Abs(chunk.Key.x - playerChunk.x), Mathf.Abs(chunk.Key.y - playerChunk.y));
                if (dist > viewDistance + 2)
                {
                    toRemove.Add(chunk.Key);
                }
            }
            
            foreach (var pos in toRemove)
            {
                Destroy(chunks[pos].gameObject);
                chunks.Remove(pos);
            }
        }
        
        private IEnumerator ChunkLoadingRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                // Continuous chunk loading optimization
            }
        }
        
        #endregion
        
        #region Public Methods
        public District GetDistrictAtPosition(Vector3 position)
        {
            Vector2 pos2D = new Vector2(position.x, position.z);
            
            foreach (var district in districts)
            {
                if (Vector2.Distance(pos2D, district.position) <= district.radius)
                {
                    return district;
                }
            }
            
            return districts[0]; // Default to corporate
        }
        
        public string GetDistrictNameAtPosition(Vector3 position)
        {
            return GetDistrictAtPosition(position).name;
        }
        
        public float GetDifficultyAtPosition(Vector3 position)
        {
            District district = GetDistrictAtPosition(position);
            
            switch (district.type)
            {
                case DistrictType.Corporate: return 3f;
                case DistrictType.TechDistrict: return 3f;
                case DistrictType.Industrial: return 2f;
                case DistrictType.Waterfront: return 2f;
                case DistrictType.Entertainment: return 2f;
                case DistrictType.Sprawl: return 1f;
                case DistrictType.Undercity: return 1f;
                case DistrictType.Park: return 0.5f;
                default: return 1f;
            }
        }
        
        #endregion
    }
    
    /// <summary>
    /// Individual chunk that handles its own geometry generation
    /// </summary>
    public class Chunk : MonoBehaviour
    {
        private Vector2Int position;
        private int size;
        private float tileSize;
        private List<District> districts;
        private GameObject[,,] tiles;
        
        public void Initialize(Vector2Int pos, int chunkSize, float tile, List<District> districtList)
        {
            position = pos;
            size = chunkSize;
            tileSize = tile;
            districts = districtList;
            
            GenerateChunk();
        }
        
        private void GenerateChunk()
        {
            tiles = new GameObject[size, 1, size];
            
            for (int x = 0; x < size; x++)
            {
                for (z = 0; z < size; z++)
                {
                    Vector3 worldPos = new Vector3(
                        (position.x * size + x) * tileSize,
                        0,
                        (position.y * size + z) * tileSize
                    );
                    
                    CreateTile(worldPos, x, z);
                }
            }
        }
        
        private void CreateTile(Vector3 position, int x, int z)
        {
            // Find which district this tile belongs to
            District district = FindDistrict(position);
            
            // Create ground
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tile.transform.parent = transform;
            tile.transform.position = position;
            tile.transform.localScale = new Vector3(tileSize - 0.1f, 0.5f, tileSize - 0.1f);
            
            // Apply district material
            Renderer renderer = tile.GetComponent<Renderer>();
            renderer.material.color = district.color * 0.3f;
            
            // Add road or building based on district
            if (ShouldHaveBuilding(position, district))
            {
                CreateBuilding(position, district);
            }
            else
            {
                CreateRoad(position, district);
            }
            
            tiles[x, 0, z] = tile;
        }
        
        private District FindDistrict(Vector3 position)
        {
            Vector2 pos2D = new Vector2(position.x, position.z);
            
            foreach (var district in districts)
            {
                if (Vector2.Distance(pos2D, district.position) <= district.radius)
                {
                    return district;
                }
            }
            
            return districts[0];
        }
        
        private bool ShouldHaveBuilding(Vector3 position, District district)
        {
            // Perlin noise for procedural placement
            float noise = Mathf.PerlinNoise(position.x * 0.1f, position.z * 0.1f);
            return noise > (1 - district.radius / 100f);
        }
        
        private void CreateBuilding(Vector3 position, District district)
        {
            float height = Random.Range(10f, 50f);
            
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.transform.parent = transform;
            building.transform.position = position + Vector3.up * height / 2;
            building.transform.localScale = new Vector3(
                Random.Range(5f, 15f),
                height,
                Random.Range(5f, 15f)
            );
            
            // Apply building material based on district
            Renderer rend = building.GetComponent<Renderer>();
            rend.material.color = district.color * 0.6f;
            
            // Add neon lights for cyberpunk effect
            AddNeonLights(building.transform, district.color);
        }
        
        private void CreateRoad(Vector3 position, District district)
        {
            // Roads are just the ground - already created
        }
        
        private void AddNeonLights(Transform parent, Color color)
        {
            // Add point lights occasionally for neon effect
            if (Random.value > 0.8f)
            {
                GameObject light = new GameObject("NeonLight");
                light.transform.parent = parent;
                light.transform.localPosition = new Vector3(0, parent.localScale.y / 2 - 1, parent.localScale.z / 2);
                
                Light neonLight = light.AddComponent<Light>();
                neonLight.type = LightType.Point;
                neonLight.color = color;
                neonLight.intensity = 2f;
                neonLight.range = 20f;
            }
        }
    }
}
