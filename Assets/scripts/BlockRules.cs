using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public abstract class Block : MonoBehaviour
{
    public Vector2Int GridPosition; // X Z position in the grid
    protected Block[,] worldGrid; // 2D array on X Z axes

    public void Initialize(Block[,] grid, Vector2Int position)
    {
        worldGrid = grid;
        GridPosition = position;
    }
}


