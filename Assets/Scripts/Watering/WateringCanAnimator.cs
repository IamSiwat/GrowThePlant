using System.Collections;
using UnityEngine;

/// <summary>
/// ติดบน GameObject ของบัวรดน้ำ
/// ต้องมี Collider (Is Trigger = true) เพื่อตรวจจับต้นไม้
/// กำหนด spoutTransform = Transform ของหัวบัว (ส่วนที่จะหมุน)
/// </summary>
public class WateringCanAnimator : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Transform ของหัวบัวรดน้ำที่จะหมุน")]
    [SerializeField] private Transform spoutTransform;

    [Header("Animation Settings")]
    [Tooltip("องศาที่หมุนลง (แกน Z) เมื่อรดน้ำ")]
    [SerializeField] private float tiltAngle = -80f;

    [Tooltip("เวลาที่ใช้หมุนลง / กลับ (วินาที)")]
    [SerializeField] private float rotateDuration = 0.5f;

    [Tooltip("เวลาค้างไว้ขณะรดน้ำ (วินาที)")]
    [SerializeField] private float holdDuration = 5f;

    [Header("Particle (Optional)")]
    [Tooltip("Particle System น้ำที่ออกจากหัวบัว (ถ้ามี)")]
    [SerializeField] private ParticleSystem waterParticle;

    // ป้องกันการกดซ้ำระหว่าง animation กำลังเล่น
    private bool isWatering = false;

    private void OnTriggerEnter(Collider other)
    {
        // ตรวจสอบว่าชนกับต้นไม้
        PlantGrowthManager plant = other.GetComponentInParent<PlantGrowthManager>();

        if (plant == null) return;          // ไม่ใช่ต้นไม้
        if (isWatering) return;             // กำลังรดอยู่แล้ว
        if (plant.IsFullyGrown) return;     // ต้นโตสุดแล้ว ไม่ต้องรดอีก

        StartCoroutine(WateringSequence(plant));
    }

    private IEnumerator WateringSequence(PlantGrowthManager plant)
    {
        isWatering = true;

        // 1) หมุนหัวบัวลง
        yield return StartCoroutine(RotateSpout(tiltAngle, rotateDuration));

        // 2) เปิด particle น้ำ (ถ้ามี)
        if (waterParticle != null)
            waterParticle.Play();

        // 3) ค้างไว้ holdDuration วินาที
        yield return new WaitForSeconds(holdDuration);

        // 4) ปิด particle น้ำ
        if (waterParticle != null)
            waterParticle.Stop();

        // 5) แจ้งต้นไม้ให้เริ่มนับถอยหลังการเจริญเติบโต
        plant.StartGrowing();

        // 6) หมุนหัวบัวกลับตำแหน่งเดิม
        yield return StartCoroutine(RotateSpout(-tiltAngle, rotateDuration));

        isWatering = false;
    }

    /// <summary>
    /// หมุน spoutTransform ไป angle องศา (แกน Z) ใช้เวลา duration วินาที
    /// </summary>
    private IEnumerator RotateSpout(float angle, float duration)
    {
        if (spoutTransform == null) yield break;

        Quaternion startRot = spoutTransform.localRotation;
        Quaternion endRot   = startRot * Quaternion.Euler(0f, 0f, angle);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration); // smooth easing
            spoutTransform.localRotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }
        spoutTransform.localRotation = endRot;
    }
}
