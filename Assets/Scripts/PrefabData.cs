using UnityEngine;
using System.Collections.Generic;

public class PrefabData 
{
    [SerializeField] private string prefabName;
    [SerializeField] private Vector3 position;
    public PrefabData(string PN, Vector3 P)
    {
        prefabName = PN;
        position = P;
    }
    public string GetPrefabName()
    {
        return prefabName;
    }
    public Vector3 GetPrefabPosition()
    {
        return position;
    }
}
