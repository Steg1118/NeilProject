using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class instantiatedecor : MonoBehaviour
{
    public float spawnRadius;
    public List<Vector3> usedTiles = new List<Vector3>();
    public GameObject player;
    public LayerMask hitlayers;
    public List<ChunkSpawnInfo> ChunkList = new List<ChunkSpawnInfo>();
    bool isSpaced;
    Vector3 currPos;

    public GameObject saveManager;
    public List<ChunkData> allChunks = new List<ChunkData>();
    private ChunkData currentChunk;
    
    [System.Serializable] public class ChunkSpawnInfo
    {
        [SerializeField] private List<int> decorsSpawnCount = new List<int>();
        [SerializeField] private List<float> spawnOverlapRadius = new List<float>();
        [SerializeField] private List<GameObject> decors = new List<GameObject>();
        [SerializeField] private List<float> percentage = new List<float>();
        public ChunkSpawnInfo(List<int> DSC, List<float> SOR, List<GameObject> D, List<float> P)
        {
            decors = D;
            spawnOverlapRadius = SOR;
            decorsSpawnCount = DSC;
            percentage = P;
        }
        public List<int> GetdecorsSpawnCount()
        {
            return decorsSpawnCount;
        }
        public List<float> GetspawnOverlapRadius()
        {
            return spawnOverlapRadius;
        }
        public List<GameObject> Getdecors()
        {
            return decors;
        }
        public List<float> Getpercentage()
        {
            return percentage;
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currPos = new Vector3(0,0,0);
        usedTiles.Add(currPos);
        transform.position = currPos;
        player = GameObject.FindGameObjectWithTag("Player");
        spawn();
        if(spawnRadius < 30)
        {
            spawnRadius = 30;
        }
    }
    void Update()
    {
        renderPrefabs();
    }
    void renderPrefabs()
    {
        ChunkData savedChunk = null; 


        if (Vector3.Distance(currPos, player.transform.position) > (spawnRadius-20))
        {
            if (Mathf.Abs(player.transform.position.y - currPos.y) > Mathf.Abs(player.transform.position.x - currPos.x))
            {
                if (player.transform.position.y > currPos.y)
                {
                    currPos += new Vector3(0, spawnRadius * 2, 0);
                    IsNeworOldChunk(currPos);
                }
                else
                {
                    currPos += new Vector3(0, -spawnRadius * 2, 0);
                    IsNeworOldChunk(currPos);
                }
            }
            else
            {
                if (player.transform.position.x > currPos.x)
                {
                    currPos += new Vector3(spawnRadius * 2, 0, 0);
                    IsNeworOldChunk(currPos);
                    
                }
                else
                {
                    currPos += new Vector3(-spawnRadius * 2, 0, 0);
                    IsNeworOldChunk(currPos);
                }
            }
            
        }
    }
    public void spawn()
    {
        currentChunk = new ChunkData();
        currentChunk.chunkCenter = currPos;


        //int j = Random.Range(0, ChunkList.Count);
        //WIP - for if ever want to make different chunk types
        int j = 0;
        for (int i = 0; i < ChunkList[j].Getdecors().Count; i++)
        {
            spawndecor(ChunkList[j].Getdecors()[i], ChunkList[j].GetdecorsSpawnCount()[i], ChunkList[j].GetspawnOverlapRadius()[i], ChunkList[j].Getpercentage()[i]);
        }

        allChunks.Add(currentChunk);
    }
    void spawndecor(GameObject decor, int spawnCount, float spawnOverlapRadius,float percentage) 
    {
        if (Random.Range(0, 100) < percentage)
        {
            for (int i = 0; i < spawnCount; i++)
            {
                isSpaced = true;
                Vector2 randomPos = new Vector2(currPos.x, currPos.y) + new Vector2(Random.Range(-spawnRadius, spawnRadius), Random.Range(-spawnRadius, spawnRadius));

                transform.position = new Vector3(randomPos.x, randomPos.y, 0);
                Collider2D overlap = Physics2D.OverlapCircle(transform.position, spawnOverlapRadius, hitlayers);


                if ((overlap != null))
                {

                    isSpaced = false;
                }

                if (isSpaced == true)
                {
                    Instantiate(decor, randomPos, decor.transform.rotation);

                    PrefabData prefabdata = new PrefabData(decor.name, new Vector3(randomPos.x, randomPos.y, 0));   
                    currentChunk.prefabs.Add(prefabdata);
                }

            }
        }
    }
    public ChunkData isInWorldSave(Vector3 CurP)
    {
        ChunkData savedChunk = null;
                    
        foreach (ChunkData chunk in saveManager.GetComponent<ChunkSaveLoadManager>().world.chunks)
        {
            if (chunk.chunkCenter == CurP) 
            {
                savedChunk = chunk;
                break;
            }
        }
        return savedChunk;
    }
    public void IsNeworOldChunk(Vector3 CurP)
    {
        ChunkData savedChunk = null;
        savedChunk = isInWorldSave(CurP);
                   
        if (!(usedTiles.Contains(CurP) || savedChunk != null))
        {
            spawn();
            usedTiles.Add(CurP);
        }
        else
        {
            saveManager.GetComponent<ChunkSaveLoadManager>().LoadChunk(savedChunk);
        }
    }
    
 
}
