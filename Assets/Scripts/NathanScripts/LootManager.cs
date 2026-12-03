using UnityEngine;

public class LootManager : MonoBehaviour
{
   //We need to create a LootManager to keep track of the lootvalue amount being added to the scene so that enough loot being spawned is gauranteed.

    //How loot is spawned in DungeonSpawnManager also needs to be changed to check the LootManager for the current loot value in the scene and compare it to the required loot value for the dungeon. If the current loot value is less than the required loot value, then more loot will be spawned until a little bit more than the required loot value is met.
   
   //LootProp lootProp; 
    //void Awake()
    //{
    //    lootProp = GetComponent<LootProp>();
    //}

    //public void LootRequiredCheck()
    //{
     //   if (lootProp != null)
       // {
         //       //Checks void SetLootRequirement in DungeonSpawnManager.cs to check LootRequirement value and compare it to the current loot value in the scene. If the current loot value is less than the required loot value, then more loot will be spawned until a little bit more than the required loot value is met.
           // if (lootProp.lootValue < DungeonSpawnManager.LootRequirement)
            //{
               //We will just move lootspawning logic here anc call it in DungeonSpawnManager.
            //}
        //}
    //}
    
}
