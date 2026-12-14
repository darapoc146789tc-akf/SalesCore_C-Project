# Building the .exe
Run this from the project folder:

```powershell
.\build-package.ps1
```

It builds everything from scratch and creates `publish\SalesManager-v<version>.zip` (the `publish` folder is not committed to Git). The zip contains:

* `SalesManager.UI.exe`, a single exe that runs without installing .NET.
* `SalesManager.UI.dll.config`, the database settings. Keep it next to the exe.
* `SalesManager.CrystalViewer.exe` with its `CrystalDecisions*.dll` / `log4net.dll` and the `Reports` folder — the SAP Crystal Reports companion viewer. Keep them next to the exe.
* `Database\SalesManager.DB.dacpac`, the database.
* `SETUP.txt`, step-by-step instructions for whoever installs it.

On the other computer, deploy the database from SSMS (right-click **Databases**, then **Deploy Data-tier Application**), set `DatabaseProfile` in the config file, and run the exe. The database is not inside the exe, so that computer still needs its own SQL Server. The Crystal Reports viewer additionally needs the SAP Crystal Reports runtime for .NET Framework (64-bit, SP25) installed on that computer; without it, the Crystal Report buttons on POS and Sales History show a warning and the rest of the app works normally.

The script needs the .NET 8 SDK and Visual Studio 2022 or 2026 with the Data storage and processing workload (which installs SQL Server Data Tools). Building the Crystal viewer also needs the SAP Crystal Reports runtime (64-bit) installed on the build machine, because that project references the runtime's assemblies from the GAC; the main app builds without it.

If Visual Studio reports that "the application which this project type is based on was not found" for `SalesManager.DB`, the SQL Server Data Tools component is missing. In the Visual Studio Installer choose **Modify**, then either install the **Data storage and processing** workload or tick **SQL Server Data Tools** under **Individual components**.

The app version is set in `SalesManager.UI/SalesManager.UI.csproj` (`<Version>`). It shows on the login screen and in the zip's file name.
