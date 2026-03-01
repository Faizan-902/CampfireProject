// Copyright 2023 Unity Technologies. All rights reserved.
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

using UnityEngine;

namespace USD.NET.Unity
{
    /// <summary>
    /// The following is based on the Pixar specification found here:
    /// https://graphics.pixar.com/usd/docs/UsdPreviewSurface-Proposal.html
    /// Transform 2d represents a node that can be used to
    /// transform 2d data (for instance, texture coordinates).
    /// The node applies the following transformation :
    /// in * scale * rotate + translation
    /// </summary>
    [System.Serializable]
    [UsdSchema("Shader")]
    public class Transform2dSample : ShaderSample
    {
        public Transform2dSample() : base()
        {
            id = new pxr.TfToken("UsdTransform2d");
        }

        public Transform2dSample(string inputConnectionPath) : this()
        {
            @in.SetConnectedPath(inputConnectionPath);
        }
        /// <summary>
        /// Counter-clockwise rotation in degrees around the origin to be applied
        /// to all components of the data.
        /// </summary>
        [InputParameter("_Rotation")]
        public Connectable<float> rotation = new Connectable<float>(0);
        /// <summary>
        /// Scale around the origin to be applied to all components of the data.
        /// </summary>
        [InputParameter("_Scale")]
        public Connectable<Vector2> scale = new Connectable<Vector2>(new Vector2(1.0f, 1.0f));
        /// <summary>
        /// Translation to be applied to all components of the data.
        /// </summary>
        [InputParameter("_Translation")]
        public Connectable<Vector2> translation = new Connectable<Vector2>(new Vector2(0.0f, 0.0f));
        /// <summary>
        /// This input provides the data. It is usually
        /// connected to a UsdPrimvarReader_float2 that
        /// will provide the data.
        /// </summary>
        [InputParameter("_Input")]
        public Connectable<Vector2> @in = new Connectable<Vector2>(new Vector2(0.0f, 0.0f));

        public class Outputs : SampleBase
        {
            public Vector2 result;
        }
        /// <summary>
        /// Outputs transformed float2 values.
        /// </summary>
        [UsdNamespace("outputs")]
        public Outputs outputs = new Outputs();
    }
}
