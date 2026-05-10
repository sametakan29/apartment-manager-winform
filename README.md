# Site Manager — Assignment

This project is a Windows Forms application written in C# for managing a residential site. It was created as a student assignment and provides separate screens for apartment and facility management, resident management, payment tracking, and pool/fitness usage tracking.

- **Course:** Spring 2024

## Contents

```
site-manager-winforms/
├── Program.cs                  # Application entry point
├── Forms/                      # UI screens
├── Mekanlar/                   # Domain models for site areas
├── Oturanlar/                  # Resident model classes
└── DosyaIslemleri/             # File handling helpers
```

Data files created at runtime in the output folder:

- `Mekan.txt` — Location records
- `Oturan.txt` — Resident records
- `Odeme.txt` — Payment records
- `HavuzKul.txt` — Pool usage records
- `Fitness.txt` — Fitness usage records

## Requirements

- Windows
- .NET 9 SDK
- Visual Studio with the Windows Forms workload

## Build & Run

1. Open the solution in Visual Studio.
2. Set `site-manager-winforms` as the startup project.
3. Build and run (F5 or Ctrl+F5).

## Usage

The application launches the main `SiteYonetimi` form, from which you can navigate to:

- Apartment and facility management
- Resident management
- Payment management
- Pool usage management
- Fitness usage management

## Notes

- This is an educational example and kept intentionally simple.
- All data is persisted to plain text files in the application output folder.

## Author

Abdülsamet Akan

## License

[MIT](https://opensource.org/licenses/MIT)
