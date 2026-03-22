# 🌱 GrowThePlant — Unity Watering Game

เกมรดน้ำต้นไม้ สร้างด้วย Unity สำหรับโปรเจกต์ Media Technology, KMUTT

---

## 🎮 Gameplay

ผู้เล่นควบคุม **บัวรดน้ำ** เข้าไปรดต้นไม้  
ต้นไม้จะเติบโตขึ้นทีละระดับ รวม **6 ระดับ** ต่อต้น

```
Seed → Small → Medium → Large → Tomato Medium → Tomato Large
```

---

## 📁 โครงสร้างโปรเจกต์

```
Assets/
└── Scripts/
    ├── Watering/
    │   └── WateringCanAnimator.cs   ← ควบคุม animation บัวรดน้ำ
    ├── Plant/
    │   └── PlantGrowthManager.cs    ← จัดการการเติบโต 6 ระดับ
    ├── Spawn/
    │   └── PlantSpawner.cs          ← spawn แปลนต้นไม้ (manual / grid)
    └── Manager/
        └── GameManager.cs           ← win condition & game state
```

---

## 🔧 Scripts Overview

### `WateringCanAnimator.cs`
ติดบน **GameObject บัวรดน้ำ** (ที่มี Collider `Is Trigger = true`)

| Field | คำอธิบาย | Default |
|---|---|---|
| `Spout Transform` | Transform หัวบัวที่จะหมุน | — |
| `Tilt Angle` | องศาที่หมุนลง (แกน Z) | `-80` |
| `Rotate Duration` | เวลาหมุน (วินาที) | `0.5` |
| `Hold Duration` | เวลาค้างขณะรดน้ำ | `5` |
| `Water Particle` | Particle System (optional) | — |

**Flow:**
```
OnTriggerEnter → หมุนหัวบัวลง (0.5s) → ค้าง 5s → หมุนกลับ → แจ้ง PlantGrowthManager
```

> ⚠️ ต้องมี **Rigidbody** (Is Kinematic ✅) บนบัวรดน้ำ ด้วย

---

### `PlantGrowthManager.cs`
ติดบน **Tomato_Plant** (parent object)

| Field | คำอธิบาย |
|---|---|
| `Plant Stages [0-5]` | ลาก 01_Seed → 06_Plant_Tomato_Large |
| `Growth Delay` | รอกี่วิหลังถูกรดน้ำก่อนโต (default `5`) |
| `OnPlantGrown` | Event เมื่อโตขึ้น 1 ระดับ |
| `OnPlantFullyGrown` | Event เมื่อโตสุด → เชื่อม `GameManager.NotifyPlantFullyGrown` |

**ContextMenu**: Right-click component → **Reset Plant** เพื่อ test ได้ทันที

---

### `PlantSpawner.cs`
ติดบน **SpawnManager**

**Mode 1 — Manual**: ลาก Empty GameObjects ใส่ `Spawn Points[]`

**Mode 2 — Auto Grid**: ติ๊ก `Use Grid Spawn`

| Field | คำอธิบาย |
|---|---|
| `Rows / Columns` | จำนวนแถว × คอลัมน์ |
| `Spacing` | ระยะห่างระหว่างแปลน (เมตร) |
| `Grid Origin` | จุดกึ่งกลาง grid |

> 💡 เห็น **Gizmo สีเขียว** ตำแหน่ง spawn ตอน Select SpawnManager ใน Scene view

---

### `GameManager.cs`
ติดบน **SceneManager** หรือ Empty GameObject

- Singleton `GameManager.Instance`
- นับจำนวนต้นที่โตสุด → fire `OnGameWin` เมื่อครบ

---

## 🚀 Quick Setup

1. **สร้าง Prefab** จาก Tomato_Plant (พร้อม `PlantGrowthManager`)
2. ติด `PlantSpawner` บน SpawnManager → ลาก Prefab ใส่
3. ติด `WateringCanAnimator` บนบัวรดน้ำ → ลาก spout transform ใส่
4. เชื่อม `PlantGrowthManager.OnPlantFullyGrown` → `GameManager.NotifyPlantFullyGrown`
5. Play!

---

## 🛠️ Dependencies

- Unity **2022.3 LTS** หรือใหม่กว่า
- Universal Render Pipeline (URP) — optional
- ไม่มี external package ที่จำเป็น

---

## 👨‍💻 ผู้พัฒนา

**Media Technology, SOA+D — KMUTT**  
I AM INNOTECH Co., Ltd.
