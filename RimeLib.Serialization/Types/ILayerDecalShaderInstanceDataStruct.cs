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
	/// LayerDecalShaderInstanceDataStruct, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILayerDecalShaderInstanceDataStruct
	{
		/// <summary>
		/// The type of LayerDecalShaderInstanceDataStruct.DecalAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILayerGraphDecalAssetBase?: 'LayerGraphDecalAssetBase' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// ILayerGraphDecalAsset?: 'LayerGraphDecalAsset' from FC25, Madden25.<br/>
		/// </remarks>
		public union DecalAssetUnion(ILayerGraphDecalAssetBase?, ILayerGraphDecalAsset?);

		/// <remarks>
		/// DecalAsset: 'LayerGraphDecalAssetBase' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, 'LayerGraphDecalAsset' in FC25, Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		DecalAssetUnion DecalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
