using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ติดบน SpawnManager
/// ใช้สำหรับ spawn แปลนต้นไม้ (PlantPlot prefab) ลงใน scene
/// 
/// วิธี Setup:
///   1. สร้าง Prefab จาก Tomato_Plant (ที่มี Dirt + 01_Seed..06_Plant_Tomato_Large)
///      → ตั้งชื่อ "PlantPlot_Prefab" แล้วลากใส่ plantPrefab
///   2. กำหนด spawnPoints[] หรือเปิด useGridSpawn เพื่อ auto-grid
///   3. กด Play หรือเรียก SpawnAll() จาก script อื่น
/// </summary>
public class PlantSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [Tooltip("Prefab ของแปลนต้นไม้ (Tomato_Plant ที่มี PlantGrowthManager ติดอยู่)")]
    [SerializeField] private GameObject plantPrefab;

    // ─── Mode 1: กำหนด Spawn Points เอง ───────────────────────────────
    [Header("Mode 1 — Manual Spawn Points")]
    [Tooltip("ลาก Empty GameObject มาเป็นจุด spawn (ใช้ตำแหน่งและ rotation ของ transform นั้น)")]
    [SerializeField] private Transform[] spawnPoints;

    // ─── Mode 2: Auto Grid ────────────────────────────────────────────
    [Header("Mode 2 — Auto Grid Spawn")]
    [SerializeField] private bool useGridSpawn = false;

    [Tooltip("จำนวนแถว (แกน Z)")]
    [SerializeField] private int rows = 2;

    [Tooltip("จำนวนคอลัมน์ (แกน X)")]
    [SerializeField] private int columns = 3;

    [Tooltip("ระยะห่างระหว่างแปลน")]
    [SerializeField] private float spacing = 2.5f;

    [Tooltip("จุดเริ่มต้นของ Grid (ถ้าไม่กำหนดจะใช้ตำแหน่งของ SpawnManager)")]
    [SerializeField] private Transform gridOrigin;

    // ─── Spawn Settings ───────────────────────────────────────────────
    [Header("Spawn Settings")]
    [Tooltip("Spawn อัตโนมัติเมื่อ Start()")]
    [SerializeField] private bool spawnOnStart = true;

    [Tooltip("ชื่อ parent object สำหรับ group plant ที่ spawn แล้ว")]
    [SerializeField] private string parentName = "SpawnedPlants";

    // ─── Runtime ──────────────────────────────────────────────────────
    private List<GameObject> spawnedPlants = new List<GameObject>();
    private Transform plantParent;

    // ──────────────────────────────────────────────────────────────────
    private void Start()
    {
        // สร้าง parent สำหรับ group
        plantParent = new GameObject(parentName).transform;
        plantParent.SetParent(transform);

        if (spawnOnStart)
            SpawnAll();
    }

    // ──────────────────────────────────────────────────────────────────
    /// <summary>
    /// Spawn แปลนทั้งหมดตาม mode ที่เลือก
    /// เรียกได้จาก script อื่น หรือจาก UI Button
    /// </summary>
    public void SpawnAll()
    {
        if (plantPrefab == null)
        {
            Debug.LogError("[PlantSpawner] ❌ plantPrefab ยังไม่ได้กำหนด!");
            return;
        }

        ClearAll(); // ล้างของเก่าก่อน spawn ใหม่

        if (useGridSpawn)
            SpawnGrid();
        else
            SpawnAtPoints();
    }

    // ─── Mode 1 ───────────────────────────────────────────────────────
    private void SpawnAtPoints()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[PlantSpawner] ⚠️ ไม่มี spawnPoints — เปิด useGridSpawn แทน");
            return;
        }

        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;
            SpawnPlant(point.position, point.rotation);
        }

        Debug.Log($"[PlantSpawner] ✅ Spawn {spawnedPlants.Count} แปลน (Manual Points)");
    }

    // ─── Mode 2 ───────────────────────────────────────────────────────
    private void SpawnGrid()
    {
        Vector3 origin = gridOrigin != null ? gridOrigin.position : transform.position;

        // Center grid ที่ origin
        float totalWidth  = (columns - 1) * spacing;
        float totalDepth  = (rows    - 1) * spacing;
        Vector3 startPos  = origin - new Vector3(totalWidth * 0.5f, 0f, totalDepth * 0.5f);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector3 pos = startPos + new Vector3(c * spacing, 0f, r * spacing);
                SpawnPlant(pos, Quaternion.identity);
            }
        }

        Debug.Log($"[PlantSpawner] ✅ Spawn {spawnedPlants.Count} แปลน (Grid {rows}×{columns})");
    }

    // ─── Core Spawn ───────────────────────────────────────────────────
    private GameObject SpawnPlant(Vector3 position, Quaternion rotation)
    {
        GameObject plant = Instantiate(plantPrefab, position, rotation, plantParent);
        plant.name = $"PlantPlot_{spawnedPlants.Count + 1:00}";
        spawnedPlants.Add(plant);
        return plant;
    }

    // ──────────────────────────────────────────────────────────────────
    /// <summary>
    /// ล้าง plant ที่ spawn ไปทั้งหมด
    /// </summary>
    public void ClearAll()
    {
        foreach (GameObject p in spawnedPlants)
        {
            if (p != null) Destroy(p);
        }
        spawnedPlants.Clear();
    }

    /// <summary>
    /// Spawn plant เพิ่ม 1 ต้น ณ ตำแหน่งที่ระบุ
    /// เรียกได้จาก script อื่น เช่น Quest System
    /// </summary>
    public GameObject SpawnSingle(Vector3 position, Quaternion rotation)
    {
        if (plantPrefab == null) return null;
        return SpawnPlant(position, rotation);
    }

    /// <summary>
    /// รายการต้นไม้ที่ spawn ไปทั้งหมด
    /// </summary>
    public List<GameObject> GetSpawnedPlants() => spawnedPlants;

    // ─── Editor Helper ────────────────────────────────────────────────
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!useGridSpawn) return;

        Vector3 origin   = gridOrigin != null ? gridOrigin.position : transform.position;
        float totalWidth = (columns - 1) * spacing;
        float totalDepth = (rows    - 1) * spacing;
        Vector3 startPos = origin - new Vector3(totalWidth * 0.5f, 0f, totalDepth * 0.5f);

        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.8f);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector3 pos = startPos + new Vector3(c * spacing, 0f, r * spacing);
                Gizmos.DrawWireCube(pos, new Vector3(1f, 0.1f, 1f));
                Gizmos.DrawSphere(pos, 0.12f);
            }
        }
    }
#endif
}
