# donem2-proje-1

## Overview

donem2-proje-1 is a Windows Forms application for managing a residential site. It provides separate screens for apartment and facility management, resident management, payment tracking, and pool/fitness usage tracking.

The application starts from the main `SiteYonetimi` form and opens these modules:

- Apartment and facility management
- Resident management
- Payment management
- Pool usage management
- Fitness usage management

## Project Structure

- `donem2-proje-1/Program.cs` starts the WinForms application.
- `donem2-proje-1/Forms/` contains the user interface screens.
- `donem2-proje-1/Mekanlar/` contains the domain models for site areas.
- `donem2-proje-1/Oturanlar/` contains resident model classes.
- `donem2-proje-1/DosyaIslemleri/` contains file handling helpers.

## Data Storage

The application stores its data in plain text files such as:

- `Mekan.txt`
- `Oturan.txt`
- `Odeme.txt`
- `HavuzKul.txt`
- `Fitness.txt`

These files are created in the application output folder when the program runs.

## Requirements

- Windows
- .NET 9 SDK
- Visual Studio with Windows Forms support

## Run

Open the solution in Visual Studio and start the `donem2-proje-1` project.

## Notes

Only the active WinForms project files are kept in the repository. The old root-level console copies were removed because they were not used by the solution.