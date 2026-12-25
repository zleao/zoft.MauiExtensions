# Changelog

All notable changes to this project should be documented in this file.

The repository now uses tag-based package versioning. When publishing a release, keep the section header aligned with the Git tag so the publish workflow can inject the matching notes into the NuGet package metadata.

## [6.2.0]

### Added

- Added .NET 11 assemblies for plain .NET, Android, iOS, Mac Catalyst and Windows with Microsoft.Maui.Controls 11.0.20. All .NET 10 targets remain available with Microsoft.Maui.Controls 10.0.130.
- The .NET 11 targets support Android API 24+, iOS 15+, Mac Catalyst 17+ (macOS 14+) and Windows 10 version 1809+. The .NET 10 minimums are unchanged.

### Changed

- Moved the sample and its Windows and Android workflows to .NET 11. The sample uses CommunityToolkit.Maui 18.0.0 and the UIKit scene lifecycle on iOS and Mac Catalyst.
- Pinned SDK 11.0.101 and workload set 11.0.101.2 for repository builds and updated the private Source Link build dependency.

## [6.1.1]

### Changed

- Updated Microsoft.Maui.Controls to 10.0.130 in the library and sample.
- Updated the library's Microsoft.SourceLink.GitHub build dependency to 10.0.405 and the sample's CommunityToolkit.Maui dependency to 16.0.0.
- Pinned the .NET SDK to 10.0.405 in both `global.json` files.
- Added XML documentation for `WeakEventSubscription` and `ZoftObservableValidator.OnErrorsChanged`.

### Fixed

- On Windows, `ServiceHelper.Current` now uses `IPlatformApplication.Current?.Services` and returns `null` before the MAUI application is initialized.

## [6.1.0]

### Changed

- Updated CommunityToolkit.Mvvm to 8.4.2 and Microsoft.Maui.Controls to 10.0.101 in the library and sample.
- Updated MinVer to 8.0.0 and Microsoft.SourceLink.GitHub to 10.0.401; kept SourceLink private to the build.
- Updated the sample's CommunityToolkit.Maui dependency to 15.0.1.
- Renamed the shared build properties file to `Directory.Build.props` for discovery on case-sensitive filesystems and removed the unsupported `MinVerMinimumMajorMinorPatch` property. Package versions remain Git-tag driven.
- Added tool-neutral repository guidance and development, architecture, and versioning documentation; removed Copilot-specific instructions.
- Corrected documentation for asynchronous work, model inheritance, and Android deployment.

## [6.0.0]

### Changed

- Updated the core library and sample app from .NET 9 MAUI to .NET 10 MAUI.
- Updated CI and Android deployment workflows to build the .NET 10 targets.
- Removed sample references to MAUI 10-deprecated APIs such as `DisplayAlert()` and deprecated `Frame` / `ListView` styles.
- Updated the sample to opt into .NET 10 `SafeAreaEdges` handling for system chrome and soft input.
- Updated task timeout and null-guard helpers to rely on modern .NET platform APIs such as `Task.WaitAsync(...)` and `ArgumentNullException.ThrowIfNull(...)`.

## [5.2.0]

### Changed

- Removed reflection logic from the weak event subscription implementation.
- Updated NuGet package references.
