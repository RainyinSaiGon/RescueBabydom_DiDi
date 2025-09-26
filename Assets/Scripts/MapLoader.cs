using UnityEngine;

public class MapLoader : MonoBehaviour
{
    public GameObject wallPrefab;   // Wall prefab
    public GameObject emptyPrefab;  // Empty space prefab (optional)
    public string mapFileName = "map"; // Map file in Resources (without extension)
    public Transform player;        // Reference to Player

    void Start()
    {
        LoadMap();
    }

    void LoadMap()
    {
        TextAsset mapFile = Resources.Load<TextAsset>(mapFileName);
        if (mapFile == null)
        {
            Debug.LogError("Map file not found in Resources!");
            return;
        }

        string[] lines = mapFile.text.Split('\n');
        int mapHeight = lines.Length;
        int mapWidth = lines[0].Length;

        // Use wallPrefab size as grid size
        Vector3 prefabSize = wallPrefab.GetComponent<Renderer>().bounds.size;

        // Calculate bottom-left origin (so map is centered at world origin)
        float mapWorldWidth = mapWidth * prefabSize.x;
        float mapWorldHeight = mapHeight * prefabSize.y;

        Vector3 origin = new Vector3(
            -mapWorldWidth / 2f + prefabSize.x / 2f,
            mapWorldHeight / 2f - prefabSize.y / 2f,
            0
        );

        // Generate map
        for (int y = 0; y < mapHeight; y++)
        {
            string line = lines[y];
            for (int x = 0; x < line.Length; x++)
            {
                char blockType = line[x];
                Vector3 position = new Vector3(
                    origin.x + x * prefabSize.x,
                    origin.y - y * prefabSize.y,
                    0
                );

                if (blockType == '#')
                {
                    Instantiate(wallPrefab, position, Quaternion.identity);
                }
                else if (blockType == '.')
                {
                    if (emptyPrefab != null)
                        Instantiate(emptyPrefab, position, Quaternion.identity);
                }
                else if (blockType == 'P')
                {
                    // Move player here
                    if (player != null)
                        player.position = position;
                }
            }
        }
    }
}
