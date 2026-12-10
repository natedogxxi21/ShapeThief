using System.Buffers;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Analytics;
using static DungeonCreator;

public class DungeonSpawnManager : MonoBehaviour
{
    //Spawn Prefabs
    public GameObject enemyPrefab;
    public GameObject itemPrefab;


 [Header("Prop Placement")]
    public PropSpawnLocation objectSpawnLocation = PropSpawnLocation.Anywhere;

    //Testing Spawns per room

    //EnemySpawning
    [UnityEngine.Range(0f, 1f)]
    public float enemySpawnChance = 0.55f;

    public int minEnemiesPerRoom = 1;
    public int maxEnemiesPerRooom = 2;

    //Item Spawning
    [UnityEngine.Range(0f, 1f)]
    public float itemSpawnChance = 0.5f;

    public float LootRequirement = 0;
    public int minItemsPerRoom = 1;
    public int maxItemsPerRoom = 2;

    Exit_Level exitLevel;  

    private int additionalMoneyRequired;

    //Object Spawning
    [Header("Room Props")]
    public List<PropSpawnSettings> props = new List<PropSpawnSettings>();

//Adding a new Room Props List for the different rooms to pull props from their own lists. 

    [Header("Room Type A")]
    public List<PropSpawnSettings> propsA = new List<PropSpawnSettings>();

    [Header("Room Type B")]
    public List<PropSpawnSettings> propsB = new List<PropSpawnSettings>();

    public Collider[] collider;

    private List<RoomGrid> roomGrids;
    private float radius;

    public enum PropSpawnLocation
    {
        Anywhere,
        EdgeOnly,
        CornerOnly,
        CenterOnly
    }

    private RoomTypes randomState;



    [System.Serializable]
    public class PropSpawnSettings
    {
        public string propName;
        public GameObject prefab;

        [UnityEngine.Range(0f, 1f)]
        public float spawnChance = 0.7f;

        public int minPerRoom = 1;
        public int maxPerRoom = 3;

        public PropSpawnLocation spawnLocation =  PropSpawnLocation.Anywhere;

        public float verticalOffset = 0.5f;   

    }
    LootProp lootProp; 

    void Start()
    {
        exitLevel = GameObject.FindGameObjectWithTag("ExitLevel").GetComponent<Exit_Level>();
        
        additionalMoneyRequired = exitLevel.additionalMoneyRequired;

        lootProp = GetComponent<LootProp>();


        //Debug.Log("Random State = Random Room, DungeonSpawnManager: " + randomRoom);

    }    

    public void SetLootRequirement(float lootRequirement)
    {
       LootRequirement = lootRequirement;
    }
    
    public void Initialize(List<RoomGrid> grids)
    {
        roomGrids = grids;
        LootRequirement = 0;
        //Since additionalMoneyRequired is not actually called at start, we have to call it here once it spawns in the scene, since it currently sits at a value of 0 at the start of loading.
        exitLevel = GameObject.FindGameObjectWithTag("ExitLevel").GetComponent<Exit_Level>();
        additionalMoneyRequired = exitLevel.additionalMoneyRequired;

        Debug.Log("New Level Loot Requirement: " + LootRequirement);
        Debug.Log("New Level Required Money: " + additionalMoneyRequired);

        SpawnDungeonContents();
    }

    
    public void SpawnDungeonContents()
    {
        DestroyAllPrefabChildren();
        //Destroy's Spawned Dungeon contents at the start
        if (roomGrids == null || roomGrids.Count == 0 )
        {
            Debug.LogWarning("DungeonSpawnManager: No room grids were provided.");
            return;
        }

     

        foreach (RoomGrid roomGrid in roomGrids)
        {
            //since Spawnmanager is trying to read grids in the starting room if i check the starting room with an if statement 
            if (roomGrid.Room.isStartingRoom)
                continue;

            SpawnEnemies(roomGrid);
            SpawnItems(roomGrid);
            SpawnObjects(roomGrid);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("EnemySpawnBlocker"))
        {
           print("Enemy Spawn Is Blocked!");

           return; 
        }
        
        
    }
    private void SpawnEnemies(RoomGrid roomGrid)
    {
        if (enemyPrefab == null)
        return;

        //Decides of the room will get enemies
        if (Random.value > enemySpawnChance)
        return;

        //Pick a random number between minimum and maximum
        int enemyCount = Random.Range(
            minEnemiesPerRoom,
            maxEnemiesPerRooom + 1);
        

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnCell cell = GetAvailableEnemyCell(roomGrid);

            if (cell == null)
            {
                Debug.LogWarning("Not enough valid cells to spawn all enemies in room.");
                return;
            }
            

            GameObject spawnedEnemy = Instantiate(
                enemyPrefab,
                cell.WorldPosition + Vector3.up * 0.25f,
                Quaternion.identity,
                transform
            );

            cell.IsOccupied = true;
        }
    }

    public void SpawnItems(RoomGrid roomGrid)
    {
        if (itemPrefab == null)
        return;

        //If LootRequirement is reached, return. No more loot will spawn.
        if (LootRequirement > additionalMoneyRequired)
       {
            Debug.Log("LootRequirement is met, no more loot will be spawned.");
           return;
        }

        //Decides if the room will get items
        //if (Random.value > itemSpawnChance)
        //return;

        int itemCount = Random.Range(
            minItemsPerRoom,
            maxItemsPerRoom + 1);
        
        for (int i = 0; i < itemCount; i++)
        {

            //Making another check before each individual spawn to see if LootRequirement is met. If it is, no more loot will spawn.
            if (LootRequirement > additionalMoneyRequired)
            {
                Debug.Log("LootRequirement is met, no more loot will be spawned. 2");
                return;
            }
            
            SpawnCell cell = GetAvailableItemCell(roomGrid);

            if(cell == null)
            {
                Debug.LogWarning("Not enough valid cells to spawn all items in room.");
                return;
            }

            GameObject spawnedItem = Instantiate(
            itemPrefab,
            cell.WorldPosition ,
            Quaternion.identity,
            transform
            );
            
            // Add value of 20 to LootRequirement to match value of loot spawned.
            LootRequirement += 20;
            Debug.Log(" Loot Requirement: " + LootRequirement);

            cell.IsOccupied = true;
        }
    }

    private void SpawnObjects(RoomGrid roomGrid)
    {
        //Instead of trying to squeeze propsA or propsB into this foreach, we should have a check up here that checks the room type first.
       if (roomGrid.RoomType == RoomTypes.GreenRooms)
        {
            Debug.Log("Green Room is Here");

        foreach (PropSpawnSettings prop in props)
        {
            if (prop == null || prop.prefab == null)
            continue;

            if (Random.value > prop.spawnChance)
            continue;

            int minCount = Mathf.Max(0, prop.minPerRoom);
            int maxCount = Mathf.Max(minCount, prop.maxPerRoom);

            int objectCount = Random.Range(minCount, maxCount + 1);

            //Here we will squeeze in the footprint stuff

            SpawnFootPrint footprintComponent = prop.prefab.GetComponent<SpawnFootPrint>();

            Vector2Int footprint = footprintComponent != null
                //wtf ?
                ? footprintComponent.Size
                : Vector2Int.one;

             for (int i = 0; i < objectCount; i++)
             {
                 SpawnCell cell = GetAvailablePropCell(roomGrid, prop.spawnLocation, footprint);

                 if(cell == null)
                 {
                     Debug.LogWarning($"No available Props");
                     break;
                 }

                Vector3 spawnPosition = cell.WorldPosition + Vector3.up * prop.verticalOffset;

                GameObject spawnedProp = Instantiate(
                 prop.prefab,
                spawnPosition,
                 Quaternion.identity,
                 transform
                 );

                 roomGrid.OccupyFootprint(cell, footprint, spawnedProp);
             }
        }
        }

        else if (roomGrid.RoomType == RoomTypes.BlueRooms)
        {
            Debug.Log("Blue Room is Here!!");
            return;
        }

        else if (roomGrid.RoomType == RoomTypes.YellowRooms)
        {
            Debug.Log("Yellow Room is Here!!!");
            return;
        }
        
        //if DungeonCreator.RoomTypes.randomRoom  

      
    }

    //Now with those 3 categories made. We make void for the GetAvailable[]Cell
private SpawnCell GetAvailableEnemyCell(RoomGrid roomGrid)
    {
        List<SpawnCell> availableCells = new List<SpawnCell>();

        foreach (SpawnCell cell in roomGrid.Cells)
        {
            if (!cell.IsOccupied && cell.CanSpawnEnemy)
            {
                availableCells.Add(cell);
            }
        }
    
     if (availableCells.Count == 0)
        return null;

     int randomIndex = Random.Range(0, availableCells.Count);

     return availableCells[randomIndex];
    
    }

    private SpawnCell GetAvailableItemCell(RoomGrid roomGrid)
    {
        List<SpawnCell> availableCells = new List<SpawnCell>();

        foreach (SpawnCell cell in roomGrid.Cells)
        {
            if (!cell.IsOccupied && cell.CanSpawnItem)
            {
                availableCells.Add(cell);
            }
        }
    
     if (availableCells.Count == 0)
        return null;

     int randomIndex = Random.Range(0, availableCells.Count);

     return availableCells[randomIndex];
    
    }
   
   //Alright this one is going to be a little complicated compared to the other ones

    private SpawnCell GetAvailablePropCell(RoomGrid roomGrid, PropSpawnLocation location, Vector2Int footprint)
   
    {

        if (roomGrid.Cells == null || roomGrid.Cells == null || roomGrid.Cells.Count == 0)
        {   
            return null;
        }

        List<SpawnCell> availableCells = new List<SpawnCell>();


        //Finding the boundaries of the room's spawn grid
        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minZ = float.MaxValue;
        float maxZ = float.MinValue;

        foreach (SpawnCell cell in roomGrid.Cells)
        {
            Vector3 pos = cell.WorldPosition;

            minX = Mathf.Min(minX, pos.x);
            maxX = Mathf.Max(maxX, pos.x);
            minZ = Mathf.Min(minZ, pos.z);
            maxZ = Mathf.Max(maxZ, pos.z);
        }



        //float centerX = (minX + maxX) /2f;
        //float centerZ = (minZ + maxZ) /2f;


        foreach (SpawnCell cell in roomGrid.Cells)
        {
            //Checks if footprints fits
            List<SpawnCell> footprintCells = roomGrid.GetCellsForFootprint(cell, footprint);

            if (footprintCells == null)
                continue;

                bool canSpawn = true;

            foreach (SpawnCell footprintCell in footprintCells)
            {
                if (footprintCell.IsOccupied || !footprintCell.CanSpawnObject)
                {
                    canSpawn = false;
                    break;
                }
            }
       
                if (!canSpawn)
                    continue;

                Vector3 pos = cell.WorldPosition;

                bool left = Mathf.Approximately(pos.x, minX);
                bool right = Mathf.Approximately(pos.x, maxX);
                bool bottom = Mathf.Approximately(pos.z, minZ);
                bool top =  Mathf.Approximately(pos.z, maxZ);
                
                bool edge = left || right || bottom || top;
                bool corner = (left || right) &&  (bottom || top);

                bool center = 
                !edge &&
                 Mathf.Abs(pos.x - (minX + maxX) / 2f)
                    <= (maxX - minX) * 0.25f &&
                 Mathf.Abs(pos.z - (minZ + maxZ) / 2f)
                    <= (maxZ - minZ) * 0.25f;

                bool matches;

            switch (location)
            {
            case PropSpawnLocation.EdgeOnly:
                matches = edge;
                break;

            case PropSpawnLocation.CornerOnly:
                matches = corner;
                break;

            case PropSpawnLocation.CenterOnly:
                matches = center;
                break;

            default:
                matches = true;
                break;
            } 

            if (matches)
                availableCells.Add(cell);
        }
    
     if (availableCells.Count == 0)
        return null;

     return availableCells[Random.Range(0, availableCells.Count)];

    }
 private void DestroyAllPrefabChildren()
    {
        while(transform.childCount != 0)
        {
            foreach(Transform item in transform)
            {
                DestroyImmediate(item.gameObject);
            }
        }
    }

    public void IncreaseEnemySpawnChance()
    {
        enemySpawnChance += 0.05f;

    }

    public void IncreaseLootSpawn()
    {
        additionalMoneyRequired += 20;
    }

}


