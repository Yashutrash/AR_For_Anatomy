# Project Charter & Synopsis

**Course Code:** CSE3728  
**Course Name:** Augmented Reality, Virtual Reality and Immersive Experience Design  
**Project Title:** AR for Anatomy – Markerless Augmented Reality Anatomical Exploration Platform  
**Target Domain:** Healthcare & Medical Education  
**Technology Stack:** Unity 2022.3 LTS, AR Foundation 5.2, ARCore / ARKit, C#, TextMeshPro  

---

## 1. Project Overview & Problem Definition
Traditional methods for learning human anatomy rely on 2D textbook diagrams, static plastic models, or cadaveric dissections. These approaches present major educational bottlenecks:
- **Spatial Misconceptions:** 2D diagrams fail to convey the complex 3D relationships, depth, and scale of internal organs (e.g., cranial nerves, renal vasculature, digestive tract).
- **Accessibility & Cost Barriers:** Physical cadavers and medical-grade anatomical mannequins are scarce, expensive, and non-interactive.
- **Marker Dependency Drawbacks:** Traditional marker-based AR requires pre-printed paper cards or physical images, limiting spontaneous learning and restricting physical motion.

### The Proposed Solution
**AR for Anatomy** leverages **Markerless Augmented Reality** (surface and horizontal plane detection) to project life-sized, high-fidelity 3D anatomical models (Brain, Skull, Kidney, and Gastrointestinal tract) onto real-world surfaces (desks, laboratory tables, or floors). Students can physically walk around the organs in Six Degrees of Freedom (6DoF), manipulate them using intuitive touch gestures, and tap individual anatomical sub-structures to reveal clinical functions and medical significance.

---

## 2. Project Objectives & Expected Outcomes
- **Objective 1 (Markerless Tracking):** Implement robust real-time surface detection using Unity AR Foundation and ARCore SLAM algorithms to anchor 3D organs without printed target markers.
- **Objective 2 (Interactive 3D Manipulation):** Deliver smooth touch-based rotational control and pinch-to-scale uniform resizing that strictly preserves the physical AR camera projection matrix.
- **Objective 3 (Interactive Anatomical Inspection):** Implement raycasting part-selection enabling users to tap specific anatomical structures (e.g., Cerebrum, Renal Cortex, Cranium) to access curated medical summaries and clinical insights.
- **Objective 4 (Human-Centered Immersive UX):** Design modern, clean mobile UI overlays with real-time surface scanning visualizers, placement reticles, and dismissible medical cards.

---

## 3. Scope & Key Features
1. **Organ Selection Hub:** Categorized entry point allowing students to select between central nervous system (Brain), skeletal system (Skull), urinary system (Kidney), and digestive system.
2. **Surface Placement & Reticle Indicator:** Visual reticle projecting onto detected horizontal surfaces indicating placement stability before anchoring.
3. **Multi-Touch Gestural Controls:** One-finger yaw rotation and two-finger uniform scaling with boundary clamping.
4. **Sub-Mesh Raycast Inspection:** Educational callout cards displaying part name, anatomical system, primary function, and clinical pathology notes.
5. **Session Management:** One-tap repositioning, placement reset, and plane mesh toggling to provide an uncluttered visual field.

---

## 4. Hardware & Software Requirements
- **Development Environment:** Unity 2022.3.62f2 LTS, Visual Studio / JetBrains Rider, Git.
- **AR Framework:** Unity AR Foundation 5.2.0, ARCore XR Plugin 5.2.0.
- **Target Deployment Devices:** ARCore-supported Android smartphones (Android 8.0+ / API 26+) or ARKit-supported iOS devices.
- **Assets:** High-resolution 3D anatomical meshes, PBR textures, optimized LODs for mobile performance (60 FPS target).

---

## 5. Feasibility & Risk Mitigation
| Risk Factor | Potential Impact | Mitigation Strategy |
| :--- | :--- | :--- |
| **Low-texture surface tracking failure** | AR plane loss on shiny/plain tables | Implement visual user guidance advising users to point towards textured floors or desks; display dynamic reticle feedback. |
| **High polygon count causing frame drops** | Thermal throttling or lag on mobile devices | Optimize 3D meshes using mobile shaders, disable real-time shadow casting on non-critical parts, and employ mesh simplification. |
| **Accidental placement during UI interaction** | Disruptive user experience | Incorporate `EventSystem.IsPointerOverGameObject` touch validation to block AR raycasting when buttons are tapped. |
