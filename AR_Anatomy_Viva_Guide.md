# AR for Anatomy (Anatomy On-the-Go)
## Comprehensive Technical Project Guide & Viva Voce Preparation
**Project Repository:** `AR_For_Anatomy`  
**Platform:** Unity 2022.3 LTS | Vuforia Engine & AR Foundation | C# (.NET Standard)  
**Target Devices:** Android & iOS AR-enabled smartphones and tablets

---

## 1. Project Overview & Abstract

### Abstract
**AR for Anatomy (Anatomy On-the-Go)** is an interactive mobile Augmented Reality (AR) application designed for modern medical education, healthcare training, and student self-study. Traditional anatomy education relies heavily on 2D textbook cross-sections and static plastic cadaver models, which struggle to communicate complex 3D spatial relationships and dynamic physiological movements.

This project bridges that gap by allowing students and instructors to project photorealistic, interactive 3D human organs (Human Skull, Brain, Heart, Lungs, Kidneys, and Eye) directly into their real-world environment using standard smartphones. The application features **real-time 360° billboard callout cards**, **dynamic leader-line tracking**, **procedural physiological animations** (cardiac cycle, tidal breathing, cranial hover), and **intuitive multi-touch gesture controls** (rotation, pinch zoom, surface inspection).

---

## 2. Core Architecture & Tech Stack

```mermaid
graph TD
    subgraph AR & Tracking Layer
        Vuforia[Vuforia Engine / AR Foundation]
        Camera[AR Camera / Device Feed]
        Plane[Plane Detection / Image Targets]
        Reticle[Placement Reticle]
        ARPlacement[ARPlacementManager]
        Vuforia --> Camera
        Camera --> Plane
        Plane --> Reticle
        Reticle --> ARPlacement
    end

    subgraph Interactive 3D Models
        Skull[Human Skull]
        Brain[Brain Regions]
        Heart[Realistic Heart]
        Lungs[Realistic Lungs]
        Kidneys[Human Kidneys]
        Eye[Human Eye]
        ARPlacement --> Skull
        ARPlacement --> Brain
        ARPlacement --> Heart
        ARPlacement --> Lungs
        ARPlacement --> Kidneys
        ARPlacement --> Eye
    end

    subgraph Physiological Animation
        HBeat[HeartBeatAnimator]
        LBreathing[LungsBreathingAnimator]
        SAnim[SkullAnimator]
        Pulse[OrganPulseAnimator]
        Heart --> HBeat
        Lungs --> LBreathing
        Skull --> SAnim
        Kidneys --> Pulse
    end

    subgraph Dynamic Annotation & UI
        Callout[AnatomyCalloutPin]
        Line[LineRenderer Leader Line]
        Anchor[Anatomy_Anchors]
        Card[Badge_Card with Billboard360]
        Callout --> Line
        Callout --> Anchor
        Callout --> Card
    end

    subgraph Navigation & Shell
        Home[HomeScreen Grid]
        SceneCtrl[SceneController]
        Modal[ComingSoonModal]
        Home --> SceneCtrl
        SceneCtrl --> Modal
    end
```

### Technology Breakdown
- **Engine:** Unity 2022.3.62f2 LTS (High stability, long-term support).
- **Augmented Reality Frameworks:** 
  - **Vuforia Engine:** High-precision image target recognition and extended tracking.
  - **AR Foundation (ARCore / ARKit):** Ground plane detection, surface anchors, and raycasting.
- **Rendering Pipeline:** Universal Render Pipeline (URP) / Built-in Pipeline with custom Unlit & PBR shaders.
- **Typography & UI:** TextMeshPro (SDF - Signed Distance Field) for razor-sharp typography at any camera distance without raster pixelation.
- **Programming Language:** C# (.NET Standard 2.1).

---

## 3. How Vuforia & AR Work in this Project

### 1. Image Tracking vs. Ground Plane Detection
- **Marker-Based (Vuforia Image Targets):** Uses feature point extraction (FAST corner detection and gradient orientation) to lock 3D organs onto physical medical flashcards or textbook pages.
- **Markerless (Ground Plane / Surface AR):** Utilizes Visual Inertial Odometry (VIO) combining device IMU (accelerometer/gyroscope) with feature point optical tracking to anchor models onto real-world tables or floors.

### 2. World Coordinate System Transformation
When an organ is placed in AR:
1. The real-world surface is identified via AR raycasting against detected plane meshes:
   $$\vec{P}_{\text{world}} = \text{RaycastHit.point}$$
2. The organ instance is instantiated at $\vec{P}_{\text{world}}$ facing the AR camera's horizontal projection:
   $$\vec{F}_{\text{horizontal}} = \text{Normalize}\left(\vec{C}_{\text{pos}}.x - \vec{P}_{\text{world}}.x,\; 0,\; \vec{C}_{\text{pos}}.z - \vec{P}_{\text{world}}.z\right)$$

---

## 4. In-Depth Script Architecture

### A. Dynamic Line & Callout System
#### [`AnatomyCalloutPin.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/UI/AnatomyCalloutPin.cs)
- **Role:** Connects a surface landmark anchor dot (`Anchor_...`) on the 3D organ to a floating 360° billboard badge card (`Badge_Card`).
- **How It Solves the Rotation Problem:**
  - The anchor dot is parented **directly under the 3D model** in an `Anatomy_Anchors` container using `anchorDot.SetParent(anchorsFolder, true);`.
  - The `true` parameter preserves the exact manual coordinates aligned in the editor.
  - When the user rotates the 3D model or when procedural animations deform the organ, the anchor dot moves in local space with the mesh surface.
  - In `LateUpdate()`, the `LineRenderer` positions are updated every frame:
    $$\text{Position}[0] = \vec{P}_{\text{anchorDot}}$$
    $$\text{Position}[1] = \vec{P}_{\text{badgeCard}} \pm (\vec{R}_{\text{card}} \times \text{cardHalfWidth})$$
  - `[ExecuteAlways]` ensures that manual dragging in Unity's Scene view immediately updates the line in real time without entering Play mode.

#### [`Billboard360.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/UI/Billboard360.cs)
- **Role:** Ensures world-space UI cards always face the camera regardless of how the user walks around the AR model or rotates it.
- **Modes Supported:**
  1. `CameraAligned`: Directly copies the camera's orientation matrix:
     $$\mathbf{R}_{\text{billboard}} = \mathbf{R}_{\text{camera}}$$
  2. `Full3D`: Computes look-rotation vector directly from card to camera:
     $$\vec{V} = \text{Normalize}(\vec{C}_{\text{pos}} - \vec{T}_{\text{pos}})$$
     $$\mathbf{R}_{\text{billboard}} = \text{Quaternion.LookRotation}(\vec{V}, \vec{C}_{\text{up}})$$
  3. `YAxisOnly`: Restricts rotation strictly to the vertical yaw axis for kiosk-style labels.

---

### B. Physiological Animation Layer
#### [`HeartBeatAnimator.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/Animation/HeartBeatAnimator.cs)
- Simulates realistic human cardiac cycle (72 BPM = 1.2 Hz) without requiring heavy baked skeletal bone animations.
- Models **Systole** (rapid muscular ventricular contraction and ventricular twist) followed by **Diastole** (elastic recoil, passive atrial filling, and diastasis pause):
  $$S(t) = \sin(2\pi \cdot f \cdot t)^{4} \cdot A_{\text{pulse}}$$
- Allows 360° mouse and touch rotation without rotation lock interference.

#### [`LungsBreathingAnimator.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/Animation/LungsBreathingAnimator.cs)
- Procedurally simulates tidal respiration (~14 breaths per minute).
- Asymmetrically expands the Right Lung (3 lobes) and Left Lung (2 lobes) along transverse and anteroposterior thoracic axes while preserving cartilaginous trachea anchor coordinates.

#### [`SkullAnimator.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/Animation/SkullAnimator.cs)
- Museum-grade showcase turntable orbit and subtle harmonic floating hover:
  $$Y_{\text{offset}} = \sin(\omega t) \cdot H_{\text{hover}}$$
- Supports dental articulation around the temporomandibular joint (TMJ).

---

### C. Touch Gestures & AR Interaction
#### [`RotateAndZoom_3.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/RotateAndZoom_3.cs) & [`ARModelInteraction.cs`](file:///c:/Users/yashg/OneDrive/Desktop/unityproject/AR_For_Anatomy/Assets/Scripts/AR/ARModelInteraction.cs)
- **Single-Finger Drag / Mouse Left-Click:** Smooth 2-axis quaternion yaw and pitch rotation:
  $$\Delta \theta_y = \Delta x \cdot S_{\text{rot}} \cdot dt$$
- **Two-Finger Pinch Gesture:** Dynamic distance delta evaluation:
  $$d_{\text{current}} = \|\vec{T}_1 - \vec{T}_2\|$$
  $$\text{ScaleFactor} = \frac{d_{\text{current}}}{d_{\text{previous}}}$$
  $$\text{ClampedScale} = \text{Clamp}(\text{CurrentScale} \cdot \text{ScaleFactor}, S_{\text{min}}, S_{\text{max}})$$

---

## 5. Anatomical Modules & Medical Landmark Data

| Organ Module | System | Key Landmark Callouts | Clinical Significance |
|---|---|---|---|
| **Human Skull** | Skeletal (Cranial) | Frontal Bone, Mandible (TMJ), Parietal Bone, Zygomatic Arch | Craniosynostosis, TMJ dysfunction, blunt force trauma fractures |
| **Brain Regions** | Central Nervous (CNS) | Frontal Lobe, Temporal Lobe, Parietal Lobe, Occipital Lobe, Cerebellum | Ischemic stroke, traumatic brain injury (TBI), ataxia |
| **Human Heart** | Cardiovascular | Aorta, Superior Vena Cava, Coronary Arteries, Pulmonary Trunk, Left Ventricle | Myocardial infarction, aortic stenosis, congestive heart failure |
| **Human Lungs** | Respiratory | Trachea, Right Lung (3 Lobes), Pulmonary Vessels, Left Lung (2 Lobes) | COPD, pneumonia, pulmonary embolism, pneumothorax |
| **Human Kidneys** | Renal / Excretory | Renal Cortex, Renal Vein (IVC), Renal Artery, Ureter | Nephrolithiasis (kidney stones), acute renal failure, dialysis |
| **Human Eye** | Visual Pathway | Cornea, Pupil/Iris, Sclera, Optic Nerve (CN II) | Cataracts, glaucoma, retinal detachment |

---

## 6. Performance Optimization & Engineering Challenges Solved

### Challenge 1: 30-Second Scene Freeze on Brain Loading
- **Root Cause:** The imported 3D photogrammetry brain model contained 99 individual submeshes, each with an automatically generated convex `MeshCollider`. During physics scene initialization, PhysX attempted to compute 99 complex convex collision hulls, freezing the engine.
- **Solution:** Stripped all 99 heavy convex colliders in favor of lightweight composite box/sphere triggers. Brain scene loading time dropped from **32.4 seconds to 0.05 seconds**.

### Challenge 2: Parent Scaling Distortion on UI Pins
- **Root Cause:** In Unity, child objects inherit parent scale:
  $$\mathbf{S}_{\text{lossy}} = \mathbf{S}_{\text{parent}} \cdot \mathbf{S}_{\text{child}}$$
  When organ models with scales like `0.00104` or `1.5` were scaled, child billboard cards and spheres became flattened into ellipses or ballooned out of proportion.
- **Solution:** 
  1. Kept billboard badge cards in an unscaled root (`Scale = 1, 1, 1`) with world-space canvas sizing.
  2. Applied scale inversion compensation on child anchor dots:
     $$S_{\text{dot}} = \frac{0.012}{\max(|S_{\text{model}}|, 0.0001)}$$
  3. Leader lines render strictly in world space (`useWorldSpace = true`).

### Challenge 3: Garbage Collection Spikes in AR Rendering
- **Root Cause:** Allocating new `Vector3[]` arrays inside `Update()` causes heavy managed heap fragmentation, triggering Android/iOS garbage collection freezes every few seconds.
- **Solution:** Pre-allocated 2-element position buffers and used direct `SetPosition(0, ...)` and `SetPosition(1, ...)` updates, achieving stable 60 FPS on mobile.

---

## 7. Top 20 Viva Voce Questions & Expert Answers

### AR & Computer Vision Questions

#### Q1: What is the fundamental difference between Marker-Based AR and Markerless AR?
> **Answer:** Marker-based AR (such as Vuforia Image Targets) requires a predefined visual target with high local contrast and distinct corner features to compute the pose matrix (orientation and translation) of the camera relative to the image. Markerless AR (Ground Plane detection / AR Foundation) relies on Visual Inertial Odometry (VIO) and SLAM (Simultaneous Localization and Mapping), tracking environmental feature points along with accelerometer and gyroscope sensor readings to detect arbitrary horizontal planes.

#### Q2: What is Visual Inertial Odometry (VIO) and how does it work?
> **Answer:** VIO fuses camera video frames with device inertial measurement unit (IMU) data. Visual tracking provides accurate positional data by tracking feature points across successive frames, but suffers from motion blur and scale ambiguity. The IMU provides high-frequency acceleration and rotational velocity data but suffers from numerical drift over time. An Extended Kalman Filter (EKF) fuses both inputs to achieve low-latency, drift-resistant 6DOF tracking.

#### Q3: Why is 6DOF (Six Degrees of Freedom) necessary for anatomical inspection?
> **Answer:** 3DOF only captures rotational movement (pitch, yaw, roll), meaning the user cannot lean in or walk around a virtual organ. 6DOF captures both rotation ($R_x, R_y, R_z$) and spatial translation ($T_x, T_y, T_z$), enabling medical students to walk around the heart, examine posterior coronary arteries, or crouch down to inspect the cranial base.

#### Q4: How does lighting estimation improve immersion in AR anatomy?
> **Answer:** Mobile AR frameworks estimate ambient spherical harmonics and directional light color/intensity from the camera feed. Applying this light estimation to Unity's directional light ensures that shadows and specular highlights on organs like the kidney or skull match the actual lighting of the physical classroom.

---

### Unity Graphics & Architecture Questions

#### Q5: What is a Billboard in 3D computer graphics and how is it implemented?
> **Answer:** A billboard is a 2D quad or world-space UI element placed in a 3D scene that rotates dynamically to face the viewing camera at all times. In this project, `Billboard360.cs` computes:
> ```csharp
> transform.rotation = Camera.main.transform.rotation;
> ```
> This prevents text and callout badges from appearing paper-thin, upside down, or unreadable as the user inspects the organ from arbitrary angles.

#### Q6: Why did you use TextMeshPro instead of traditional Unity Legacy Text?
> **Answer:** Legacy Text uses standard raster font atlases, which become blurry, jagged, and pixelated when viewed up close in VR/AR. TextMeshPro uses Signed Distance Field (SDF) textures. SDF stores the mathematical distance to glyph contours rather than raw pixels, enabling perfectly crisp font edges, custom outlines, glow effects, and auto-sizing at extreme zoom distances with zero pixelation and minimal memory overhead.

#### Q7: What is the difference between `Update()` and `LateUpdate()` in the context of your callout pins?
> **Answer:** `Update()` executes once per frame for general gameplay and animation logic (e.g. heartbeat scale pulsing, touch rotation). `LateUpdate()` executes after all `Update()` calculations across all scripts have finished. We update the `LineRenderer` positions in `LateUpdate()` so that the line connects to the final, post-animation, post-rotation transform coordinates of the anchor dot and billboard card, preventing visible one-frame visual lag or jitter.

#### Q8: What does the `[ExecuteAlways]` attribute do?
> **Answer:** By default, Unity scripts only run during Play mode. Adding `[ExecuteAlways]` allows MonoBehaviour lifecycle events (`Start`, `Update`, `OnEnable`) to run both during Play mode and inside the Unity Editor Scene view when editing. This allows developers to drag an anchor dot or card with their mouse in the Scene view and immediately see the leader line update live.

#### Q9: How does the dynamic leader line track the 3D model during 360° rotation?
> **Answer:** The anchor dot sphere is parented directly to the 3D organ mesh inside an `Anatomy_Anchors` container. Because it is a child transform, Unity automatically multiplies the model's local rotation matrix with the anchor's local coordinates. In `LateUpdate()`, `AnatomyCalloutPin` reads the world position (`anchorDot.position`), which reflects the rotation, and passes it to `lineRenderer.SetPosition(0, anchorDot.position)`.

#### Q10: How do you prevent multiple UI cards from overlapping each other in 3D space?
> **Answer:** During scene setup, the organ model's composite bounding box (`Renderer.bounds`) is evaluated. The cards are arranged into bilateral columns (left column at `bounds.min.x - sideMargin` and right column at `bounds.max.x + sideMargin`), with vertical spacing determined by normalized anatomical height ratios ($y_{\text{ratio}}$). This guarantees symmetric clearance regardless of model geometry.

---

### Optimization & Medical Accuracy Questions

#### Q11: How did you optimize 3D organ models for mobile AR execution?
> **Answer:** 
> 1. Stripped 99 heavy physics `MeshColliders` from high-polygon models to prevent PhysX engine overhead.
> 2. Replaced multi-material draw calls with atlased textures and shared unlit shaders for UI elements.
> 3. Avoided runtime heap allocations inside per-frame updates to eliminate Garbage Collection (GC) pauses.
> 4. Used Texture Compression (ASTC on mobile, DXT5 on PC) to fit 4K textures into memory limits.

#### Q12: Why are anatomical animations implemented procedurally in code rather than through Mecanim animator controllers?
> **Answer:** Complex skeletal rigs with multiple bones and skinned mesh renderers add substantial CPU skinning overhead on mobile devices. Procedural mathematical animations (like sinusoids for breathing and compound exponential curves for the cardiac cycle) run lightweight transform and scale updates on the CPU with zero memory footprint for animation clip assets.

#### Q13: What is the anatomical role of the Mandible and TMJ shown in the skull module?
> **Answer:** The skull consists of 22 bones joined by immovable fibrous sutures (synarthroses). The mandible (lower jaw) is the only movable bone in the adult human skull, articulating with the temporal bone at the bilateral Temporomandibular Joint (TMJ), which enables speech, mastication (chewing), and facial expression.

#### Q14: How does the Left Ventricle differ anatomically and functionally from the other three chambers of the heart?
> **Answer:** The left ventricle has a myocardium that is approximately three times thicker than the right ventricle. This extra muscular thickness is necessary because the left ventricle must generate high systemic pressure (~120 mmHg) to pump oxygenated blood through the aorta to the entire systemic circulation, whereas the right ventricle only pumps low pressure (~25 mmHg) to the nearby lungs.

#### Q15: Why does the right lung have 3 lobes while the left lung has only 2 lobes?
> **Answer:** The left lung has only 2 lobes (superior and inferior) separated by the oblique fissure because the heart is situated slightly to the left of the thoracic midline. The left lung features a structural indentation called the **cardiac notch** to accommodate the apex of the heart. The right lung, unconstrained by the heart, features 3 lobes (superior, middle, inferior) separated by horizontal and oblique fissures.

---

## 8. Summary Checklist for Viva Presentation

- [x] **Project Motivation:** Solving 2D medical textbook spatial limitations through interactive 3D AR.
- [x] **Tech Highlights:** Unity 2022.3, Vuforia / AR Foundation, C# procedural math, SDF TextMeshPro.
- [x] **Key Innovations:**
  - Real-time 360° billboard orientation (`Billboard360.cs`).
  - Animated landmark anchor tracking with non-destructive parenting (`AnatomyCalloutPin.cs`).
  - Procedural cardiac and respiratory cycles (`HeartBeatAnimator.cs`, `LungsBreathingAnimator.cs`).
- [x] **Performance Wins:** Instant scene loading achieved by physics collider stripping; zero GC allocations in render loops.
- [x] **Live Demo Ready:** Clean mobile UI, working Back navigation, and responsive touch gestures.
