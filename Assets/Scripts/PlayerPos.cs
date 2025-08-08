using UnityEngine;

public class PlayerPos
{

    public Vector3 PlayerWorldPos;
    

    public PlayerPos()
    {

    }
    public void FillData(PlayerMovement player)
    {
        this.PlayerWorldPos = player.transform.localPosition ;
    }
    public void ReturnData(PlayerMovement player)
    { 
        player.transform.localPosition  = this.PlayerWorldPos;
    }


}
