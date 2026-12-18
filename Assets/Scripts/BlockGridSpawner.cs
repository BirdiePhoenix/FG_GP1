using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class BlockGridSpawner : MonoBehaviour
{
    public GameObject blockPrefab;   // your dirt block prefab
    public int width = 15;           // blocks to the right (X)
    public int layers = 8;           // blocks going down (Y)
    public int depth = 1;            // blocks going back (Z) - keep 1 for side view
    public float blockSize = 1f;     // size of one block (match the prefab's scale)

#if UNITY_EDITOR
    [ContextMenu("Spawn Blocks")]
    void SpawnBlocks()
    {
        if (blockPrefab == null)
        {
            Debug.LogWarning("Please drag a block prefab into the Block Prefab slot first.");
            return;
        }

        for (int y = 0; y < layers; y++)
        {
            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < depth; z++)
                {
                    // create a copy that stays linked to the prefab
                    GameObject block = (GameObject)PrefabUtility.InstantiatePrefab(blockPrefab, transform);
                    block.transform.localPosition = new Vector3(x, -y, z) * blockSize;
                    Undo.RegisterCreatedObjectUndo(block, "Spawn Blocks");
                }
            }
        }
    }

    [ContextMenu("Clear Blocks")]
    void ClearBlocks()
    {
        // delete all spawned blocks (children of this object)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);
        }
    }
#endif
}