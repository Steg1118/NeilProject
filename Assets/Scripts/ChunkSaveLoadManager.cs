using System.IO;
using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class ChunkSaveLoadManager : MonoBehaviour
{
    public instantiatedecor SpawnManager;
    public WorldData world = new WorldData();


    public void SaveWorld()//must update saving chunk data for next step in my saving world attempted s
    {
        world.chunks = SpawnManager.allChunks;

        string json = JsonUtility.ToJson(world, true);
        File.WriteAllText(Application.dataPath + "/WorldData.json", json);
    }

    public void LoadChunk(ChunkData curChunk)
    {
       if (curChunk == null)
       {
           return;
       }
         foreach (PrefabData prefab in curChunk.prefabs)
        {
            GameObject prefabAsset = Resources.Load<GameObject>(prefab.GetPrefabName());

            if (prefabAsset != null)
            {
                GameObject obj = Instantiate(prefabAsset, prefab.GetPrefabPosition(), prefabAsset.transform.rotation);

                obj.transform.parent = SpawnManager.transform;
            }
        }

    }
}



