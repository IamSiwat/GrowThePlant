using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// ติดบน Tomato_Plant (GameObject parent)
/// ลาก GameObject แต่ละ stage ใส่ plantStages[] ตามลำดับ:
///   [0] = 01_Seed
///   [1] = 02_Plant_Small
///   [2] = 03_Plant_Medium
///   [3] = 04_Plant_Large
///   [4] = 05_Plant_Tomato_Medium
///   [5] = 06_Plant_Tomato_Large
/// </summary>
public class PlantGrowthManager : MonoBehaviour
{
    [Header("Plant Stages (ลำดับ 0-5)")]
    [Tooltip("ลาก 01_Seed ถึง 06_Plant_Tomato_Large ใส่ตามลำดับ")]
    [SerializeField] private GameObject[] plantStages;

    [Header("Growth Settings")]
    [Tooltip("หลังถูกรดน้ำแล้ว รอกี่วิก่อนโต (วินาที)")]
    [SerializeField] private float growthDelay = 5f;

    [Header("Growth Effects (Optional)")]
    [Tooltip("Particle เมื่อต้นไม้โต (ถ้ามี)")]
    [SerializeField] private ParticleSystem growthParticle;

    [Tooltip("เล่น sound เมื่อต้นโต (ถ้ามี)")]
    [SerializeField] private AudioSource growthSound;

    [Header("Events")]
    public UnityEvent OnPlantGrown;          // เรียกเมื่อโตขึ้นระดับหนึ่ง
    public UnityEvent OnPlantFullyGrown;     // เรียกเมื่อถึง level สุดท้าย

    // ระดับปัจจุบัน (0 = เมล็ด, 5 = ใหญ่สุด)
    private int currentLevel = 0;

    // ป้องกันการนับถอยหลังซ้อน
    private bool isGrowing = false;

    // Property สาธารณะ ให้ WateringCanAnimator เช็คได้
    public bool IsFullyGrown => currentLevel >= plantStages.Length - 1;
    public int CurrentLevel  => currentLevel;

    private void Start()
    {
        InitializeStages();
    }

    /// <summary>
    /// แสดงเฉพาะ stage แรก ซ่อนที่เหลือ
    /// </summary>
    private void InitializeStages()
    {
        for (int i = 0; i < plantStages.Length; i++)
        {
            if (plantStages[i] != null)
                plantStages[i].SetActive(i == currentLevel);
        }
    }

    /// <summary>
    /// เรียกจาก WateringCanAnimator หลัง animation รดน้ำจบ
    /// </summary>
    public void StartGrowing()
    {
        if (isGrowing)       return;  // กำลังนับถอยหลังอยู่
        if (IsFullyGrown)    return;  // โตสุดแล้ว

        StartCoroutine(GrowAfterDelay());
    }

    private IEnumerator GrowAfterDelay()
    {
        isGrowing = true;

        // นับถอยหลัง growthDelay วินาที
        yield return new WaitForSeconds(growthDelay);

        GrowToNextLevel();

        isGrowing = false;
    }

    private void GrowToNextLevel()
    {
        if (IsFullyGrown) return;

        // ซ่อน stage ปัจจุบัน
        if (plantStages[currentLevel] != null)
            plantStages[currentLevel].SetActive(false);

        // เลื่อนไป stage ถัดไป
        currentLevel++;

        // แสดง stage ใหม่
        if (plantStages[currentLevel] != null)
            plantStages[currentLevel].SetActive(true);

        // เล่น effect (ถ้ามี)
        if (growthParticle != null) growthParticle.Play();
        if (growthSound != null)    growthSound.Play();

        // Fire events
        OnPlantGrown?.Invoke();

        if (IsFullyGrown)
            OnPlantFullyGrown?.Invoke();

        Debug.Log($"[PlantGrowth] {gameObject.name} grew to level {currentLevel + 1}: " +
                  $"{plantStages[currentLevel].name}");
    }

    /// <summary>
    /// รีเซ็ตกลับเป็น Seed (เพื่อ replay หรือ test)
    /// </summary>
    [ContextMenu("Reset Plant")]
    public void ResetPlant()
    {
        StopAllCoroutines();
        isGrowing    = false;
        currentLevel = 0;
        InitializeStages();
    }
}
