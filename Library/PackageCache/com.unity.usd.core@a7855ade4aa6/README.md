# USD Core: USD v23.02 C# Bindings for Unity

This package provides the core USD libraries and C# bindings. It does not
provide any of the optional plugins or imaging features from the full USD
distribution. For importing USD assets, see com.unity.importer.usd.
For exporting USD assets, see com.unity.formats.usd.

OpenUSD (Universal Scene Description) is a framework developed by Pixar, intended for the interchange of 3D computer graphics data, collaborative editing, and designed to meet the needs of large-scale film and visual effects production. You can [read more about the USD format on Pixar's website.](https://openusd.org/release/intro.html)

This package is the base for the Unity [USD Importer](https://docs.unity3d.com/Packages/com.unity.importer.usd@latest) and [USD Exporter](https://docs.unity3d.com/Packages/com.unity.exporter.usd@latest) packages. If you want to import USD files into Unity, or export USD files from Unity, see **Understanding the Unity USD Packages** below.

If you would like to use Unity's USD Importer or Exporter packages it is not necessary to manually install this package. If, however, you want to write your own custom USD tools based on the USD Core C# Bindings provided in this package, then you can manually install this package without needing either the USD Importer or Exporter packages installed.

## Requirements

* Windows / OSX / Linux
* Unity version: 2023.1 and up.

For further details on systems requirements for Unity 2023 please see [here.](https://docs.unity3d.com/2023.3/Documentation/Manual/system-requirements.html), Please note that forthcoming releases will follow our new naming scheme: Unity 6 Preview and Unity 6 (final LTS release).

## Installing the Package

This package is automatically installed if you install either the USD Importer or USD Exporter packages.

To install the package, you must use the "Install By Name" option in the Package Manager window:

1. Go to **Window** > **Package Manager** to open the Package Manager window.
1. Click the **Add (+)** dropdown menu, and select "Install package by name..."
1. Enter `com.unity.usd.core` into the text field that is displayed.
1. Click the **Install** button.

## Understanding the Unity USD Packages

There are multiple USD packages available for Unity which each have different purposes. It's important to understand the differences so that you can use the correct one for your purposes.

- **Unity USD Importer** ([com.unity.importer.usd](https://docs.unity3d.com/Packages/com.unity.importer.usd@latest))<br/>A new, officially supported package which provides import functionality from USD files into the Unity Editor. Based on the USD Core package.

- **USD Exporter** ([com.unity.exporter.usd](https://docs.unity3d.com/Packages/com.unity.exporter.usd@latest))<br/>An experimental package which provides export functionality from the Unity Editor to USD files. Based on the USD Core package.

- **USD Core** ([com.unity.usd.core](https://docs.unity3d.com/Packages/com.unity.usd.core@latest)) (**_This Package_**)<br/>(Imported automatically when you import the Unity USD Importer or Exporter package). This package provides Unity�s officially supported C# bindings for the underlying C++ USD API, and determines which version of the USD format that Unity supports. To see which version of the USD format is supported, see the USD Core package's description in the Unity Editor's **Package Manager** window.

- **Legacy USD Experimental Package** ([com.unity.formats.usd](https://docs.unity3d.com/Packages/com.unity.formats.usd@latest))<br/>An older experimental package which provided import and export functionality, but has only legacy support, and will soon be deprecated.


Unless you are already using the old experimental package in your project, you should use this new package (com.unity.importer.usd) to import USD assets into your project.


## Samples

The USD Core package also includes samples to help you get started.

Use Package Manager to import the samples into your Assets folder :

![USD samples import](Documentation~/Images/USD_samples_import.png)

# License

USD Core is licensed under the terms of the Apache license.
See [LICENSE.md](LICENSE.md) for more information.
