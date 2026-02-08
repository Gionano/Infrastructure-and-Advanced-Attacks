# Infrastructure & Advanced Attacks

**Focus:** Command, Control, and Complex Attacks.  
**Language:** C# (.NET 8.0)

This project is a "Capstone" implementation demonstrating advanced infrastructure and attack simulations. It includes tools for Active Directory enumeration, ransomware simulation, and a Command & Control (C2) agent prototype.

## Components

### 1. Active Directory Enumeration Tool
**File:** `ADEnumerator.cs`
*   **Concept:** Uses the LDAP protocol to map users, groups, and computers within a Windows Domain without triggering immediate alerts.
*   **Purpose:** To understand Active Directory structure and identify potential privilege escalation paths.
*   **Requirements:** Must be run on a machine joined to a domain or via VPN with access to a Domain Controller.

### 2. Custom Ransomware Simulator
**File:** `RansomwareSimulator.cs`
*   **Concept:** A program that encrypts a specific folder using AES encryption and attempts to decrypt it back.
*   **Purpose:** To test the effectiveness of backup/restore solutions and behavioral analysis of Antivirus/EDR solutions.
*   **Usage:**
    1.  Create a dummy folder with test files.
    2.  Run the simulator and provide the path to the dummy folder.
    3.  Observe encryption (files renamed to `.enc`).
    4.  Press Enter to decrypt and restore files.

### 3. C2 Agent (Command & Control)
**File:** `C2Agent.cs`
*   **Concept:** A simulation of an implant/agent that runs on a compromised host.
*   **Architecture:**
    *   **Agent:** Beacons to a Teamserver to receive commands.
    *   **Server:** (Simulated) Receives connections.
*   **Features:** Heartbeat mechanism, simulated command polling.
*   **Note:** In a full production Red Team scenario, agents are often written in C++, Rust, or Go for performance and evasion. This C# implementation demonstrates the logic.

## Prerequisites

*   .NET 8.0 SDK
*   Windows OS (Required for `System.DirectoryServices` AD Enumeration)
*   IDE: JetBrains Rider, Visual Studio, or VS Code

## How to Run

1.  Clone the repository.
2.  Open the solution in your IDE.
3.  Build the project to restore NuGet packages (specifically `System.DirectoryServices`).
4.  Run the application.
5.  Select a module from the menu:
    *   `1` for AD Enumeration
    *   `2` for Ransomware Simulation
    *   `3` for C2 Agent Simulation

## Disclaimer

**EDUCATIONAL PURPOSE ONLY.**  
This software is designed for educational purposes, authorized security testing, and red teaming simulations. Do not use this software on systems you do not own or do not have explicit permission to test. The authors are not responsible for any misuse or damage caused by this software.
