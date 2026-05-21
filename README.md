# BMICalculator

Cross-platform .NET MAUI BMI Calculator — a small, polished demo app that computes Body Mass Index (BMI), classifies the result, and displays a contextual icon and message.

---

## Key features

- Cross-platform: Android, iOS, MacCatalyst, and Windows via .NET MAUI (targeting .NET 10)
- Lightweight, single-purpose UI for quick BMI calculation
- Clean separation: MainPage handles input and navigation; BMIResault page displays formatted result and state

## Quick demo

- Enter height (cm) and weight (kg) on the main screen
- Tap Calculate to navigate to the result page
- Result page shows BMI (one decimal place), a state label (Underweight / Normal / Overweight) and a matching icon

## How it works (implementation notes)

- Calculation (MainPage.xaml.cs): bmi = weight / (height/100)^2
- Result handling (BMIResault.xaml.cs): BMIRes enum and small switch-based classifier:
  - bmi >= 25 -> OverWeighed
  - 18.5 < bmi < 25 -> Normal
  - otherwise -> UnderWeighted

## Requirements

- .NET 10 SDK
- Visual Studio 2022/2026 or later with the .NET MAUI workload (or dotnet CLI supporting MAUI)
- A device/simulator for Android, iOS, macOS or Windows

## Build & run

Using Visual Studio
1. Open the solution at BMICalculator/BMICalculator.csproj
2. Select target platform (Android, Windows, iOS, MacCatalyst)
3. Run (F5) or Deploy

Using dotnet CLI (example build)
1. dotnet build BMICalculator/BMICalculator.csproj -f net10.0

Note: Use platform-specific run/deploy commands or the appropriate TFM for simulator/device deployment.

## Suggested improvements

- Input validation and friendly error messages for non-numeric or missing inputs
- Unit selection (metric/imperial) and conversions
- Accessibility improvements and localization
- Add automated unit tests for BMI classification logic

## Contributing

- Fork, create a feature branch, add tests if applicable, and open a pull request
- Keep UI changes small and include screenshots in PR descriptions

## License

This repository currently has no license file. Add a LICENSE (for example MIT) if you want to make the project reusable by others.

---

Short repository description (for GitHub repo summary)

Cross-platform .NET MAUI BMI Calculator — computes BMI, classifies health state, and displays a contextual icon. Targets Android, iOS, MacCatalyst and Windows on .NET 10.
