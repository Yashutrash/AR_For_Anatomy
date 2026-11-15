# Storyboard & Experience Flow

**Project:** AR for Anatomy (Markerless AR)  
**Course Code:** CSE3728  

---

## 1. Architectural Experience Flow Diagram

```mermaid
flowchart TD
    A([Launch Application]) --> B[Home Screen: Category Selection]
    B -->|Select Brain / Skull / Kidney / Gastrointestinal| C[Enter AR Camera Session]
    C --> D[Scan Environment for Flat Surfaces]
    D -->|Plane Detected by ARCore| E[Display Placement Reticle on Floor/Table]
    D -->|No Surface Found| D
    E -->|User Taps on Reticle / Surface| F[Anchor 3D Anatomy Model at Position]
    F --> G[Auto-Hide Plane Meshes & Reveal Control Bar]
    
    subgraph Interaction Loop
        G --> H1[1-Finger Drag: Rotate Model Around Y-Axis]
        G --> H2[2-Finger Pinch: Scale Model In / Out]
        G --> H3[Physical Movement: Walk 360° Around Model]
        G --> H4[Tap on Organ Part: Raycast Selection]
    end

    H4 --> I[Display Anatomical Bottom Sheet Card]
    I -->|Read Function & Clinical Notes| I
    I -->|Tap Dismiss Button| G

    G -->|Tap 'Reposition'| D
    G -->|Tap 'Reset'| C
    G -->|Tap 'Back'| B
```

---

## 2. Screen-by-Screen Storyboard

### Scene 1: Home Screen (Organ Selection Hub)
- **Visual Description:** Clean, medical-themed modern UI featuring high-contrast interactive cards.
- **Components:**
  - Application Title: *"AR For Anatomy - Interactive Immersive Explorer"*
  - Organ Selection Buttons:
    1. Brain (Neuroanatomy)
    2. Human Skull (Craniofacial Osteology)
    3. Kidney (Renal Physiology)
    4. Gastrointestinal System (Digestive Tract)
  - Settings / Information Icon.
- **User Action:** User taps their desired organ card (e.g. Brain) to launch the AR session.

---

### Scene 2: AR Environment Scanning & Reticle Tracking
- **Visual Description:** Fullscreen live camera feed. A gentle banner appears at the top: *"Slowly point your camera at a flat surface (table or floor)..."*
- **AR Behavior:**
  - ARCore / AR Foundation scans feature points and forms horizontal polygon planes.
  - When a valid surface is hit, a stylish circular reticle appears, tracking the surface contours and orienting towards the camera normal.
- **User Action:** User moves the phone slightly until the reticle sits stably where they wish to place the organ.

---

### Scene 3: Surface Placement & Spatial Anchoring
- **Visual Description:** User taps the screen or the reticle.
- **AR Behavior:**
  - The selected 3D anatomical model is instantiated directly at the hit point.
  - The model auto-orients facing the student.
  - The yellow surface detection grid smoothly fades out to prevent visual noise.
  - Bottom control pill appears: [Reposition] [Toggle Planes] [Reset] [Back].
- **User Action:** The student observes the life-sized organ resting stably on their table or floor.

---

### Scene 4: Multi-Touch Gestural Inspection
- **Interactions:**
  - **Rotation:** Swiping horizontally with one finger rotates the organ smoothly around its vertical axis.
  - **Pinch-to-Zoom:** Pinching with two fingers expands or shrinks the organ's scale between `0.05x` and `1.5x` without warping the camera view.
  - **True 6DoF:** The student physically steps closer or walks around the table to inspect posterior and anterior views.

---

### Scene 5: Anatomical Part Raycasting & Educational Callout
- **Visual Description:** Student taps directly on an anatomical substructure (e.g., the *Frontal Lobe* or *Renal Pelvis*).
- **Behavior:**
  - A raycast selects the tapped collider and applies a subtle highlight glow.
  - A bottom-sheet card slides in displaying:
    - **Structure Name:** e.g., *Frontal Lobe*
    - **System:** *Central Nervous System*
    - **Primary Function:** *Governs cognitive functions including memory, emotion, motor control, and reasoning.*
    - **Clinical Note:** *Damage to this region can lead to behavioral alterations or Broca's aphasia.*
- **User Action:** User reviews the medical details and taps "X" to continue exploration.
