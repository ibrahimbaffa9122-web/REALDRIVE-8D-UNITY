# REALDRIVE 8D — Vehicle Catalogue addition

This package adds the first structured vehicle catalogue script.

## Upload to GitHub
1. Extract this ZIP.
2. Open the REALDRIVE-8D-UNITY repository.
3. Choose **Add file → Upload files**.
4. Upload the `VehicleCatalogue.cs` file while preserving its folders:
   `Assets/REALDRIVE8D/Scripts/Vehicles/VehicleCatalogue.cs`
5. Commit the change.

If GitHub's mobile upload screen does not preserve folders, create the folders in the repository using **Add file → Create new file**, enter the full path above as the filename, then paste the script contents.

## What this adds
- Vehicle categories: Sedan, Muscle, Supercar, Bus, Truck.
- Vehicle IDs, display names, PC prices and tunable performance values.
- A Unity ScriptableObject catalogue asset.
- Duplicate-ID warnings and basic value validation in the Unity Editor.

This is source code, not a playable build. The catalogue asset itself must be created inside Unity after the project is opened.
