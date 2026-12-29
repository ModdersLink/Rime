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
	/// ComputeTextureStaticState, declared in Dingo, Dingo_1.0.32.5, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Morrison.<br/>
	/// </remarks>
	public interface IComputeTextureStaticState
	{
		/// <remarks>
		/// ThreadGroupCount: 'Vec3' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 ThreadGroupCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Samplers: 'ComputeTextureParameterSamplerInternal[]' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		IList<IComputeTextureParameterSamplerInternal> Samplers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shader: 'ShaderProgram' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2020674742 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		ShaderProgram Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x787c029b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x787c029b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x900f130c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x900f130c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputTexture: 'TextureResourceHandle' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		ITextureResourceHandle OutputTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreadGroupCountIsTextureSizeDivider: 'Boolean' in Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		bool ThreadGroupCountIsTextureSizeDivider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAsyncCompute: 'Boolean' in Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		bool AllowAsyncCompute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
