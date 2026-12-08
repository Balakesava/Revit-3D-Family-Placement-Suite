# Automated 3D Family Placement & Modeling Tools (Revit API)

A modular **Autodesk Revit API** add-in written in **C# / .NET** (supporting **Revit 2024–2026** across `.NET Framework 4.8` and `.NET 8.0`) demonstrating condition-driven 3D family placement, project rule persistence, real-time parameter updates, and non-blocking WPF UI integration.

## Key Features

- **Condition-Driven 3D Placement (`Commands/AutoPlaceCommand.cs`):** Uses `ReferenceIntersector` 3D raycasting and host boundary analysis to detect adjacent walls/structural faces, select matching `FamilySymbol` types, and orient placed elements automatically.
- **Extensible Storage Rules (`Storage/ProjectRulesStorage.cs`):** Persists project-level sizing and naming rules inside `ProjectInformation` using Revit `SchemaBuilder` and `Entity`.
- **Real-Time Parameter Sync (`Updaters/ElementParameterUpdater.cs`):** Registers an `IUpdater` via `UpdaterRegistry` to automatically update element naming/coding parameters whenever tracked elements are added or modified.
- **Modeless WPF + `IExternalEventHandler` (`Handlers/LiveSyncHandler.cs`, `UI/LiveSyncWindow.xaml`):** Enables engineers to adjust placement dimensions and trigger live Revit model updates without blocking the Revit viewport.

## Project Structure

```text
Revit-3D-Family-Placement-Suite/
├── App.cs                            # IExternalApplication, Ribbon setup, IUpdater registration
├── RevitFamilyPlacement.csproj       # Multi-version Revit 2024–2026 (.NET 4.8 / .NET 8) build
├── RevitFamilyPlacement.addin        # Revit Add-in manifest
├── Commands/
│   └── AutoPlaceCommand.cs           # 3D raycasting + rule-based FamilyInstance placement
├── Storage/
│   └── ProjectRulesStorage.cs        # ExtensibleStorage SchemaBuilder/Entity read & write
├── Updaters/
│   └── ElementParameterUpdater.cs    # Dynamic IUpdater for live parameter synchronization
├── Handlers/
│   └── LiveSyncHandler.cs            # IExternalEventHandler for modeless WPF updates
└── UI/
    ├── LiveSyncWindow.xaml           # Non-blocking WPF control panel
    └── LiveSyncWindow.xaml.cs
```

## Tech Stack

- **Language & Runtime:** C#, .NET Framework 4.8 (Revit 2024), .NET 8.0-windows (Revit 2025–2026)
- **APIs & UI:** Autodesk Revit API (`RevitAPI`, `RevitAPIUI`), WPF
- **Patterns:** `IExternalApplication`, `IExternalCommand`, `IExternalEventHandler`, `IUpdater`, `ExtensibleStorage`

## Build & Run

1. Open `RevitFamilyPlacement.csproj` in Visual Studio 2022 or build via CLI:
   ```bash
   dotnet build -c "Release R25"
   ```
2. Copy the compiled `RevitFamilyPlacement.dll` and `RevitFamilyPlacement.addin` to `%AppData%\Autodesk\Revit\Addins\<RevitVersion>\`.
3. Launch Revit and open the **BIM Automation** Ribbon tab.
