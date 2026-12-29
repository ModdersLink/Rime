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
	/// PcaTextureSetStaticState, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPcaTextureSetStaticState
	{
		/// <remarks>
		/// WeightBufferHandle: 'ParamDbKeyData' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Data: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Morrison.<br/>
		/// </remarks>
		IParamDbKeyData WeightBufferHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PcaTextureSet: 'PcaComponentTexture[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPcaComponentTexture?> PcaTextureSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderBlock: 'ShaderParameterBlockHandle' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IShaderParameterBlockHandle ShaderBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
