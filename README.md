# Windows Simple Optimizer

A lightweight, portable, and straightforward command-line utility designed to run directly from a USB flash drive. It serves as a quick shortcut to automate essential Windows system maintenance and health checks.

## Features

1. **Temporary Files Cleanup:** Recursively cleans user and system temporary folders (`%temp%` and `C:\Windows\Temp`) while silently bypassing locked or in-use files.
2. **High-Performance Power Plan:** Optional shortcut to instantly switch Windows to the Ultimate/High-Performance power scheme (`powercfg`).
3. **DISM Image Repair:** Optional execution of the Deployment Image Servicing and Management tool with real-time progress output.
4. **SFC System Scan:** Mandatory automatic execution of the System File Checker (`sfc /scannow`) to verify and repair system integrity, featuring color-coded results and automated logging.
5. **Smart Logging:** Automatically generates an activity log (`OtimizadorLog.txt`) directly in the application directory.

## Requirements

* Windows 10 or Windows 11.
* Administrator privileges (the application includes an embedded manifest to request elevation automatically).

## Built With

* **C# / .NET** (Compiled as Self-Contained and Single-File with Trimming enabled for a minimal footprint).

## Usage

1. Download or compile the executable.
2. Run `OtimizadorWindows.exe` as **Administrator**.
3. Follow the on-screen prompts.
