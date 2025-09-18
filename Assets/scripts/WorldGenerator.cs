using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("World Size")]
    public int width = 10;
    public int depth = 10;

    [Header("Block Prefabs")]
    public Block waterPrefab;
    public Block grassPrefab;

    [Header("Island Settings")]
    public int numberOfIslands = 10;
    public int minIslandSize = 3;
    public int maxIslandSize = 8;

    private Block[,] worldGrid;

    void Start()
    {
        worldGrid = new Block[width, depth];      

        GenerateWorld();        
    }

    public void GenerateWorld()
    {
        // fill entire grid with water
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                PlaceBlock(waterPrefab, new Vector2Int(x, z));
            }
        }

        // generate islands
        for (int i = 0; i < numberOfIslands; i++)
        {
            GenerateIsland();
        }
    }

    void PlaceBlock(Block prefab, Vector2Int pos)
    {
        if (worldGrid[pos.x, pos.y] != null)
        {
            Destroy(worldGrid[pos.x, pos.y].gameObject); // destroy block if one is there
        }

        Vector3 worldPos = new Vector3(pos.x, 0, pos.y);
        Block newBlock = Instantiate(prefab, worldPos, Quaternion.identity, transform);
        newBlock.Initialize(worldGrid, pos);
        worldGrid[pos.x, pos.y] = newBlock;
    }

    void GenerateIsland()
    {
        // pick random island center
        int posX = Random.Range(0, width);
        int posZ = Random.Range(0, depth);
        Vector2Int islandPos = new Vector2Int(posX, posZ);

        // pick random island radius
        int islandSize = Random.Range(minIslandSize, maxIslandSize + 1);

        // replace water with grass within radius
        for (int x = -islandSize; x <= islandSize; x++)
        {
            for (int z = -islandSize; z <= islandSize; z++)
            {
                Vector2Int pos = new Vector2Int(islandPos.x + x, islandPos.y + z);

                // check bounds of map
                if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= depth)
                    continue;

                // make the island circular using sqrt
                float distance = Mathf.Sqrt(x * x + z * z);
                if (distance <= islandSize)
                {
                    PlaceBlock(grassPrefab, pos);
                }
            }
        }
    }
}
