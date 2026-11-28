using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BlockSaveSystem : MonoBehaviour
{
    [Header("Block Prefabs (size 5)")]
    public GameObject[] blockPrefabs; // 0–4

    [Header("Runtime")]
    public GameObject lastSpawned;

    private string savePath;

    [System.Serializable]
    public class BlockData
    {
        public int blockType;
        public float x, y, z;
    }

    [System.Serializable]
    public class LevelData
    {
        public List<BlockData> blocks = new List<BlockData>();
    }

    void Awake()
    {
        savePath = Application.persistentDataPath + "/level.json";
    }

    // -----------------------------
    // PLACE BLOCK
    // -----------------------------
    public void PlaceBlock(int type, Vector3 pos)
    {
        GameObject obj = Instantiate(blockPrefabs[type], pos, Quaternion.identity);

        // Tag it so we know it's a block
        obj.tag = "Block";

        // Store type
        BlockType bt = obj.AddComponent<BlockType>();
        bt.type = type;

        // Track last placed block
        lastSpawned = obj;

        // Parent under this object for organization
        obj.transform.SetParent(transform);
    }

    // -----------------------------
    // SAVE LEVEL
    // -----------------------------
    public void SaveLevel()
    {
        LevelData data = new LevelData();

        foreach (Transform child in transform)
        {
            if (child.CompareTag("Block"))
            {
                BlockType bt = child.GetComponent<BlockType>();

                BlockData bd = new BlockData();
                bd.blockType = bt.type;

                Vector3 p = child.position;
                bd.x = p.x;
                bd.y = p.y;
                bd.z = p.z;

                data.blocks.Add(bd);
            }
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Saved to: " + savePath);
    }

    // -----------------------------
    // LOAD LEVEL
    // -----------------------------
    public void LoadLevel()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogError("No save file found!");
            return;
        }

        ClearLevel();

        string json = File.ReadAllText(savePath);
        LevelData data = JsonUtility.FromJson<LevelData>(json);

        foreach (var bd in data.blocks)
        {
            Vector3 pos = new Vector3(bd.x, bd.y, bd.z);

            GameObject obj = Instantiate(blockPrefabs[bd.blockType], pos, Quaternion.identity);
            obj.tag = "Block";

            BlockType bt = obj.AddComponent<BlockType>();
            bt.type = bd.blockType;

            obj.transform.SetParent(transform);

            lastSpawned = obj;
        }
    }

    // -----------------------------
    // CLEAR LEVEL
    // -----------------------------
    public void ClearLevel()
    {
        List<GameObject> toDelete = new List<GameObject>();

        foreach (Transform child in transform)
        {
            if (child.CompareTag("Block"))
                toDelete.Add(child.gameObject);
        }

        foreach (var obj in toDelete)
            Destroy(obj);
    }
}
