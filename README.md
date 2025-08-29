# Thesis Project

## Introduction

Welcome to the documentation for my BSc thesis project. This document serves as a comprehensive guide to understanding the development and usage of the virtual environment created for the thesis project.

### Project Overview

The project focuses on creating a virtual environment using Unity 2022.3.9f1, OpenXR plugin for Unity, and the Universal Render Pipeline (URP). It incorporates hand tracking from Meta and is designed to be compatible with Oculus Quest 2 and 3.

### Objective

The primary objective of the project is to modify the virtual Interpupillary Distance (IPD) of a player within the virtual environment. This modification alters the perceived scale of objects and affects gravity accordingly.

### Features

- Utilizes Unity 2022.3.9f1 for development.
- Integrates the OpenXR plugin for Unity for VR compatibility.
- Implements hand tracking from Meta for enhanced interaction.
- Compatible with Oculus Quest 2 and 3 VR headsets.
- Modifies virtual IPD to alter object scale and gravity perception.

### Implementation Details

Participants begin with a tutorial phase, where they familiarize themselves with object interaction in VR by grabbing and manipulating simple objects. This ensures they understand the mechanics before beginning the main experiment.

Following the tutorial, participants complete a series of trials where they throw a ball toward a target under varying conditions of scale and gravity. The tested scales range from 0.1 to 1.0 in 0.1 increments, resulting in 10 distinct scale conditions. Each scale is tested under two different gravity conditions: normal gravity (1g) and reduced gravity (0.1g). The order of trials is randomized to prevent order effects and bias.

During each trial, participants complete the throwing task and then answer the question: "Did the ball use normal gravity?" by selecting either "Yes" or "No." The system records multiple data points per trial, including:

Participant response (binary: 1 = "Yes," 0 = "No")

Ball collision coordinates (where the ball lands relative to the target)

Trial parameters (scale and gravity condition)

This structured approach ensures that each participant experiences a balanced and randomized set of conditions. The collected data will later be analyzed using a mixed-effects logistic regression model to determine the scale at which participants can no longer reliably distinguish between normal and altered gravity.

## Setup and Requirements

### Hardware Requirements

- Oculus Quest 2 or 3 VR headsets

### Software Requirements

- Unity 2022.3.9f1
- OpenXR plugin for Unity
- Universal Render Pipeline (URP)
- Compatible drivers for Oculus and Meta devices

## Usage

1. Ensure all hardware and software requirements are met.
2. Open the Unity project containing the virtual environment.
3. Set up the scene with the desired parameters for the virtual IPD modification.
4. Build and deploy the project to the Oculus Quest 2 or 3 headset.
5. Follow the on-screen instructions to participate in the virtual environment tasks.

## Conclusion

This documentation provides a comprehensive overview of the thesis project "Virtual Environment Modification of Interpupillary Distance (IPD) using Unity". By following the provided instructions, users can understand the project's objectives, features, and implementation details, as well as how to set up and utilize the virtual environment for research or educational purposes.
