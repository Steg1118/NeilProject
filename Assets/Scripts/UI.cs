using UnityEngine;
using System.Collections;
public class UI : MonoBehaviour
{
    public GameObject Inventory;
    public GameObject canvas;
    int InvenPos = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        InventoryManagement();
    }
    void InventoryManagement()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            moveInv();
            InvenPos = InvenPos * -1;
            Time.timeScale = Time.timeScale + InvenPos;
        }
    }
    void moveInv()
    {
        if (InvenPos == 1)
        {
            Inventory.transform.position = canvas.transform.position;
        }
        else
        {
            Inventory.transform.position = new Vector3(Inventory.transform.position.x, Inventory.transform.position.y+10000, 0f);
        }
        
    }
   
        
       
    
}
