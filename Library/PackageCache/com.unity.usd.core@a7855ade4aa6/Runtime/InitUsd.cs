// Copyright 2017 Google Inc. All rights reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Runtime.CompilerServices;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using USD.NET;
using USD.NET.Unity;

namespace Unity.USD.Core
{
    public static class InitUsd
    {
        private static bool m_usdInitialized;
        private static DiagnosticDelegate m_delegate;

        public static bool Initialize()
        {
            if (m_usdInitialized)
            {
                return true;
            }

            m_usdInitialized = true;

            try
            {
                // The TypeBinder will generate code at runtime as a performance optimization, this must
                // be disabled when IL2CPP is enabled, since dynamic code generation is not possible.
#if ENABLE_IL2CPP
                TypeBinder.EnableCodeGeneration = false;
                Debug.Log("USD: Dynamic code generation disabled for IL2CPP.");
#endif

                // Type registration enables automatic conversion from Unity-native types to USD types (e.g.
                // Vector3[] -> VtVec3fArray).
                UnityTypeBindings.RegisterTypes();

                // The DiagnosticDelegate propagates USD native errors, warnings and info up to C# exceptions
                // and Debug.Log[Warning] respectively.
                m_delegate = new DiagnosticDelegate();

                pxr.TfDiagnosticMgr.GetInstance().AddDelegate(m_delegate);

#if UNITY_EDITOR
                AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
                AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
#endif
            }
            catch (System.Exception ex)
            {
                Debug.LogException(ex);
                return false;
            }

            return true;
        }

#if UNITY_EDITOR
        // When the domain is reloaded, the delegate is destroyed but is still
        // registered to the DiagnosticMgr
        // We handle this by detecting the domain reload, removing the delegate
        // and creating a new one after the domain reload has taken place
        public static void OnBeforeAssemblyReload()
        {
            if (m_usdInitialized)
            {
                pxr.TfDiagnosticMgr.GetInstance().RemoveDelegate(m_delegate);
            }
        }

        public static void OnAfterAssemblyReload()
        {
            if (m_usdInitialized)
            {
                m_delegate = new DiagnosticDelegate();
                pxr.TfDiagnosticMgr.GetInstance().AddDelegate(m_delegate);
            }
        }
#endif
    }
}
