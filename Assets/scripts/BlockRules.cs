using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public abstract class Block : MonoBehaviour
{
    public GameObject currentBlock = null;

    public static Vector3 blockSize = new Vector3(1, 1, 1);

    Block[] blocks = new Block[1];

    public virtual void Start()
    {
        currentBlock = this.gameObject;
       
    }

    public virtual void Update()
    {
        
    }

        public virtual bool CheckForNeighbor(Block blockCheck)
        {
            
            return false;
        }       

        public virtual void PlaceBlock(GameObject blocktoPlace)
        {
            Debug.Log("Dirt: placing");
            Instantiate(blocktoPlace, blockSize, Quaternion.identity);
        }
}


