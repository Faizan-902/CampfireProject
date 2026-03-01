# USD Core API Reference

The version of USD supported in this package release is **v23.02**.

## Overview

This package provides a C# API which mirrors the names and parameters of the methods in the corresponding [USD C++ API](https://openusd.org/23.02/api/index.html). In many cases the C# API methods call directly through to their C++ equivalent.

All of the common USD modules are provided, such as Usd, UsdGeom, UsdShade, Sdf, and more. However, because this package is still in development, there are still some modules, APIs, and methods which are not yet availiable as C# API bindings.

Here are some examples of the mapping from C# to C++:

| **C#** | **C++** |
| :--- | :--- |
| [UsdStage.Open(string filePath, UsdStage.InitialLoadSet load)](pxr.UsdStage.html#pxr_UsdStage_Open_System_String_pxr_UsdStage_InitialLoadSet_) | [USDStage::Open(const std::string& filePath, InitialLoadSet load=LoadAll)](https://openusd.org/23.02/api/class_usd_stage.html#abd74eb9ec70572c2dadaf4cd07144380) |
| [USDShadeShader.GetInput(TfToken name)](pxr.UsdShadeShader.html#pxr_UsdShadeShader_GetInput_pxr_TfToken_) | [UsdShadeShader::GetInput(const TfToken &name) const](https://openusd.org/23.02/api/class_usd_shade_shader.html#a6424c331cdf1248389dcafc2c651cf72) |
| [UsdPrim.ApplyAPI(TfToken schemaIdentifier, TfToken instanceName)](pxr.UsdPrim.html#pxr_UsdPrim_ApplyAPI_pxr_TfToken_pxr_TfToken_) | [UsdPrim::ApplyAPI(const TfToken &schemaIdentifier, const TfToken &instanceName) const](https://openusd.org/23.02/api/class_usd_prim.html#ae6dc2591cd03480560ae83e936bf7cc2) |

We recommend consulting the API documentation at [OpenUSD API](https://openusd.org/23.02/api/index.html) to find detailed instructions on how to use the API.

## Disclaimer

The primary purpose of this USD Core package pre-release is to support the requirements of the [Unity USD Importer](https://docs.unity3d.com/Packages/com.unity.importer.usd@latest) and [USD Exporter](https://docs.unity3d.com/Packages/com.unity.exporter.usd@latest) packages.

This package is at the [pre-release](https://docs.unity3d.com/Manual/pack-preview.html) state in Unity's [package lifecycle](https://docs.unity3d.com/Manual/upm-lifecycle.html). As such the OpenUSD API coverage and documentation provided by this package are still evolving. Bugs, feedback and features requests can be logged by following the guidance [here.](https://unity.com/releases/editor/qa/bug-reporting).
