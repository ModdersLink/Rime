///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// VehicleRenderingBlueprint, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IVehicleRenderingBlueprint :
		IStreamableMeshBlueprint
	{
		/// <remarks>
		/// AmbientShadowShader: 'SurfaceShaderInstanceDataStruct' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Excalibur, { VectorParameters: null, VectorArrayParameters: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, Shader: null, SurfaceShaderName: "" } in Roboto.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct AmbientShadowShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
