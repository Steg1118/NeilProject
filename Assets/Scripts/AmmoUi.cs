using UnityEngine;
using TMPro;
public class AmmoUi : MonoBehaviour
{
    TextMeshProUGUI tmp;
    public PlayerMovement pscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();

    }

    // Update is called once per frame
    void Update()
    {
        tmp.text = pscript.ammoCount + "/" + pscript.ammoStored;
    }
}
