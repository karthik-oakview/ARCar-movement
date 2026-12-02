# ARCar Movement

An interactive augmented reality car prototype developed using
Unity and C# during my summer research internship at Clemson
University International Center for Automotive Research (CU-ICAR).

## Internship

- Institution: Clemson University
- Research Center: CU-ICAR
- Period: June – July 2026
- Focus: Augmented Reality and 3D Interaction

## Overview

This project explores how augmented reality can be used to place
and interact with virtual objects in a physical environment.

The application is designed to detect a physical surface,
place a virtual 3D car at a selected location, and allow
users to control the car using touchscreen directional buttons.

## Project Objectives

- Explore augmented reality development using Unity.
- Understand AR plane detection and raycasting.
- Implement virtual object placement.
- Develop interactive vehicle movement controls.
- Explore mobile-based 3D visualization.

## Key Features

- AR environment tracking
- Physical surface detection
- Touch-based virtual car placement
- Interactive 3D vehicle visualization
- Forward and reverse movement
- Left and right rotation
- Touchscreen directional controls

## Technologies Used

| Technology | Purpose |
|---|---|
| Unity 6000.3.19f1 | Application development |
| C# | Application logic and interaction |
| AR Foundation 6.3.5 | Augmented reality framework |
| ARCore 6.3.5 | Android AR provider |
| ARKit 6.3.5 | iOS AR provider |
| XR Interaction Toolkit 3.3.2 | XR interaction components |
| Universal Render Pipeline 17.3.0 | Rendering |
| Unity Rigidbody | Vehicle position and rotation |
| ARCADE - FREE Racing Car | Third-party 3D vehicle asset |

## System Architecture

    Mobile Device and Camera
              |
              v
         AR Foundation
              |
              v
    Plane Detection and Raycasting
              |
              v
      Virtual Car Placement

    Touchscreen Directional Buttons
              |
              v
          ButtonHold.cs
              |
              v
        CarController.cs
              |
              v
      Rigidbody Movement and Rotation

## Core Scripts

### CarSpawner.cs

Handles touch-based object placement using ARRaycastManager.

When the user taps a detected plane, the script instantiates
the configured car prefab at the raycast hit position.

The script is designed to spawn one car.

### CarController.cs

Implements virtual vehicle movement and rotation.

The controller uses Rigidbody.MovePosition and
Rigidbody.MoveRotation during Unity's FixedUpdate cycle.

Supported controls:

- Forward
- Reverse
- Left
- Right

### ButtonHold.cs

Handles touchscreen pointer-down and pointer-up events.

Each directional button updates the corresponding movement
state in CarController.

## Project Structure

    ARCar-movement/
    ├── Assets/
    │   ├── ButtonHold.cs
    │   ├── CarController.cs
    │   ├── CarSpawner.cs
    │   ├── Scenes/
    │   │   └── SampleScene.unity
    │   ├── ARCADE - FREE Racing Car/
    │   ├── Samples/
    │   ├── Settings/
    │   └── XR/
    ├── Packages/
    │   ├── manifest.json
    │   └── packages-lock.json
    └── ProjectSettings/

## Getting Started

### Requirements

- Unity Hub
- Unity Editor 6000.3.19f1
- Appropriate mobile build support
- Compatible AR-enabled mobile device

### Open the Project

1. Clone or download this repository.
2. Open the project folder using Unity Hub.
3. Allow Unity to restore the required packages.
4. Open Assets/Scenes/SampleScene.unity.
5. Review the XR Plug-in Management configuration.
6. Verify the car prefab and input handling settings.
7. Configure the project for the intended mobile platform.
8. Build and test on a compatible AR-enabled device.

### Prototype Configuration

The current project configuration should be reviewed before
building.

The CarSpawner must reference a prefab containing the required
Rigidbody and CarController components.

The touch input implementation must also be compatible with
the project's active input handling configuration.

## My Contribution

- Explored augmented reality application development.
- Worked with Unity and C#.
- Implemented virtual object placement using AR raycasting.
- Developed vehicle movement and rotation controls.
- Integrated touchscreen directional buttons.
- Integrated an existing 3D vehicle asset into the AR scene.
- Explored interactive automotive visualization.

## What I Learned

This internship introduced me to augmented reality and
interactive 3D application development.

I gained experience working with Unity scenes, C# scripting,
AR tracking concepts, object placement, touch input,
and Rigidbody-based movement.

The project helped me understand how virtual objects can
be integrated into real-world environments.

## Limitations and Future Improvements

- Further device testing and prototype validation
- Improved surface tracking and object placement
- Improved vehicle movement and interaction
- Refined touchscreen interface
- Cross-platform compatibility testing
- Improved project stability

## Acknowledgments

This project was developed as part of my learning experience
during a summer research internship at Clemson University
International Center for Automotive Research.

The project uses Unity packages, XR sample assets, and the
ARCADE - FREE Racing Car third-party asset.

All third-party assets remain subject to their respective
licenses and ownership terms.

## Disclaimer

This is a student-developed exploratory AR prototype.

It is not an official Clemson University software product
or a production automotive augmented reality system.
