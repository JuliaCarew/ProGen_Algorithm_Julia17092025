using UnityEngine;

public class Dirt : Block
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        
    }

    // Update is called once per frame
    public override void Update()
    {
        
    }

    public override bool CheckForNeighbor(Block blockCheck)
    {
        return false;
    }

    public override void PlaceBlock(GameObject blocktoPlace)
    {
        base.PlaceBlock(this.gameObject);
    }
}
