using UnityEngine;
using System.Collections;
public class UI : MonoBehaviour
{
    GameObject Inventory;
    int InvenPos = 1;
    Vector3 hiddenPos;
    Vector3 shownPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform Inventorytransform = transform.Find("Inventory");
        Inventory = Inventorytransform.gameObject;
        hiddenPos = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y-10000, gameObject.transform.position.z);
        shownPos = transform.position;
        Inventory.transform.position = hiddenPos;
    }

    // Update is called once per frame
    void Update()
    {
        InventoryManagement();
    }
    void InventoryManagement()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(slideUI());
            InvenPos = InvenPos * -1;
            Time.timeScale = Time.timeScale + InvenPos;
        }
    }
    IEnumerator slideUI()
    {
        if (InvenPos == 1)
        {
            while (Vector3.Distance(Inventory.transform.position, shownPos) > 1f)
            {
                Inventory.transform.position = Vector3.MoveTowards(Inventory.transform.position, shownPos, 50f);
                yield return new WaitForSecondsRealtime(.00001f);
            }
        }
        else
        {
            while (Vector3.Distance(Inventory.transform.position, hiddenPos) > 1f)
            {
                Inventory.transform.position = Vector3.MoveTowards(Inventory.transform.position, hiddenPos, 50f);
                yield return new WaitForSecondsRealtime(.00001f);
            }
        }
    }
   
        
       
    
}
