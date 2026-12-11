using System.Collections.Generic;
using UnityEngine;

public class HexTile : MonoBehaviour
{
    public float detectionRadius;                               // should be roughly 3.75f, but left changeable in inspector
    public LayerMask tileLayer;
    public List<HexTile> adjacentTiles = new List<HexTile>();   // accessible list of adjacencies

    public GameObject tileModel;
    MeshRenderer meshRenderer;
    public Material[] materials;    // 0:generic, 1: movement, 2: attack

    void Awake()
    {
        meshRenderer = tileModel.GetComponent<MeshRenderer>();
        adjacentTiles.Clear();  // in case any inspector mistakes happen
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius, tileLayer);    // detect all nearby tile colliders

        foreach (Collider collider in hitColliders)
        {
            HexTile tile = collider.GetComponent<HexTile>();

            if (tile != null && tile != this && !adjacentTiles.Contains(tile))  // if tile exists, is not the current tile, and is not in list of adjacencies
            {
                adjacentTiles.Add(tile);
            }
        }
    }

    public void SetMaterial(int index)
    {
        if (meshRenderer != null && index >= 0 && index < materials.Length) meshRenderer.sharedMaterial = materials[index];
    }
}
