# SOLIDWORKS assembly automation

Build the AG03 R11 glider from 80 component definitions. The C# builder creates 19 extrusions from dimensions and imports 61 STEP files, including two film surfaces. It positions components in a fixed assembly and records material and mass information.

[View the assembled model and design notes](https://github.com/TonyMaxwell17/Aerospace-Engineering/tree/main/CAD/SolidWorks/AG03-R11)

## Inputs

- [list.csv](native/list.csv) contains the component ID, material, mass, volume, geometry path, extrusion flag and bounding coordinates. Rows with flag 1 use the bounds directly.
- [density.csv](native/density.csv) supplies material and density values for the finishing pass.
- [R11.cs](native/R11.cs) builds parts and the assembly. [Finish.cs](native/Finish.cs) applies the final materials and checks the reopened model.

## Build on Windows

Use a fresh checkout, SOLIDWORKS 2026 with default templates and the .NET Framework C# compiler. Copy the installed SolidWorks.Interop.sldworks.dll and SolidWorks.Interop.swconst.dll into the native folder. Compile from PowerShell at the repository root.

~~~powershell
.\native\compile.ps1
~~~

## Generate the assembly

Save any open work and use an isolated SOLIDWORKS session. These commands write CAD files, change material properties and close generated documents. The builder skips existing parts, so use a fresh output directory containing only R11.sldmat when changing inputs.

~~~powershell
.\native\R11.exe build
.\native\Finish.exe stock
~~~

Check SW/build.log and SW/finish.log before using SW/AG03_R11.SLDASM. Keep all generated parts beside the assembly. The mass estimate for flight also includes items outside the CAD model.
