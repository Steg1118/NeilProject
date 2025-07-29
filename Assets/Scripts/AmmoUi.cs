using UnityEngine;
using TMPro;
public class AmmoUi : MonoBehaviour
{
    TextMeshProUGUI tmp;
    public GunMovement gunscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();

    }

    // Update is called once per frame
    void Update()
    {
        tmp.text = gunscript.ammoCount + "/" + gunscript.ammoStored;
    }
}
