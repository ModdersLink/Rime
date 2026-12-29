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
	/// TraceLayerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ITraceLayerData
	{
		/// <remarks>
		/// TraceShader: 'SurfaceShaderInstanceDataStruct' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Contact.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct TraceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StencilColorIndex: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint StencilColorIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
