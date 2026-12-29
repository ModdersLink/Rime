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
	/// PcaComponentTexture, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IPcaComponentTexture :
		ITextureModifier
	{
		/// <summary>
		/// The type of PcaComponentTexture.TextureParameterHandles, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;uint&gt;: 'UInt32[]' from Contact.<br/>
		/// IList&lt;IParamDbKeySerialized&gt;: 'ParamDbKeySerialized[]' from Morrison.<br/>
		/// </remarks>
		public union TextureParameterHandlesUnion(IList<uint>, IList<IParamDbKeySerialized>);

		/// <summary>
		/// The type of PcaComponentTexture.VectorParameterHandle, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Contact.<br/>
		/// IParamDbKeySerialized: 'ParamDbKeySerialized' from Morrison.<br/>
		/// </remarks>
		public union VectorParameterHandleUnion(uint, IParamDbKeySerialized);

		/// <remarks>
		/// Weights: 'PcaComponentWeights' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IPcaComponentWeights? Weights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParameterHandles: 'UInt32[]' in Contact, 'ParamDbKeySerialized[]' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		TextureParameterHandlesUnion TextureParameterHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParameterValues: 'TextureBaseAsset[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<ITextureBaseAsset?> TextureParameterValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VectorParameterHandle: 'UInt32' in Contact, 'ParamDbKeySerialized' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Blittable in Morrison.<br/>
		/// Default: 0 in Contact, { Data: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		VectorParameterHandleUnion VectorParameterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
