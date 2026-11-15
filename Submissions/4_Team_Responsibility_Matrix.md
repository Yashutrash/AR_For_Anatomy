# Team Responsibility Matrix

**Course Code:** CSE3728  
**Project:** AR for Anatomy – Markerless Augmented Reality Anatomical Exploration Platform  
**Team Composition:** 3–5 Members (RACI Model)  

> **RACI Definitions:**  
> - **R – Responsible:** The person who performs the activity / writes the code / creates the asset.  
> - **A – Accountable:** The individual with ultimate ownership for completion and quality.  
> - **C – Consulted:** Team members who provide input and support.  
> - **I – Informed:** Team members updated on progress and results.  

---

## 1. Team Roles & Member Allocation Table

| Project Module / Activity | Lead AR Engineer (Member 1) | 3D Asset & Graphics Specialist (Member 2) | UI/UX & Interaction Designer (Member 3) | QA, Testing & Tech Writer (Member 4) |
| :--- | :---: | :---: | :---: | :---: |
| **Problem Definition & Project Charter** | A / C | C | C | R |
| **Storyboard & User Flow Design** | C | C | A / R | C |
| **3D Anatomy Model Sourcing & Optimization** | I | A / R | C | I |
| **Unity Project Setup & XR Configurations** | A / R | C | I | I |
| **Markerless Plane Detection (AR Foundation)** | A / R | I | C | I |
| **Placement Reticle & Surface Tracking** | A / R | C | C | I |
| **Gestural Controls (1-finger rotate, pinch zoom)** | R | I | A / C | I |
| **Sub-Mesh Raycast & Anatomy Part Selection** | A / R | C | C | I |
| **Mobile UI System & TextMeshPro Cards** | C | I | A / R | C |
| **Educational Medical Content Curation** | I | C | C | A / R |
| **Multi-Device Testing & Frame Rate Profiling** | C | C | C | A / R |
| **Final Documentation, PPT & Demo Video** | C | C | C | A / R |

---

## 2. Individual Contribution Logs

- **Member 1 (Lead AR Engineer):**
  - Configured Unity XR Management, ARCore/AR Foundation pipeline.
  - Authored `ARPlacementManager.cs` for raycasting and plane anchoring.
  - Implemented `ARModelInteraction.cs` with scale/rotation smoothing.

- **Member 2 (3D Asset & Graphics Specialist):**
  - Sourced and optimized 3D models for Brain, Skull, Kidney, and Gastrointestinal tract.
  - Set up materials, textures, mesh colliders, and level of detail (LOD) for mobile performance.
  - Structured anatomical hierarchy for sub-part selection.

- **Member 3 (UI/UX & Interaction Designer):**
  - Designed wireframes, user flow, and color scheme matching medical aesthetics.
  - Authored `ModernUIButton.cs` and `ARUIController.cs`.
  - Built the responsive canvas with scanning guidance, placement actions, and info card bottom sheets.

- **Member 4 (QA, Testing & Documentation Specialist):**
  - Formulated the Project Charter, Progress Reports, and Final Technical Report.
  - Curated anatomical information, physiological functions, and clinical notes for `AnatomyPartData.cs`.
  - Conducted cross-device testing on Android/iOS and verified frame-rate stability.
