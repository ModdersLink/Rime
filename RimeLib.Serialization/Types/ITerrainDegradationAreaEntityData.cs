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
	/// TerrainDegradationAreaEntityData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface ITerrainDegradationAreaEntityData :
		ITileAreaEntityData
	{
		/// <remarks>
		/// TextureIndexOffset: 'UInt32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		uint TextureIndexOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DegradationMultiplier: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float DegradationMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskShader: 'SurfaceShaderInstanceDataStruct' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Tunguska.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct MaskShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplacementShader: 'SurfaceShaderInstanceDataStruct' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Tunguska.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct DisplacementShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
