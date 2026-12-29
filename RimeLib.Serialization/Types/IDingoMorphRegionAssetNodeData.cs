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
	/// DingoMorphRegionAssetNodeData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoMorphRegionAssetNodeData :
		IDingoMorphNodeData
	{
		/// <summary>
		/// The type of DingoMorphRegionAssetNodeData.RegionWeights, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x8d1e9a92?: '_type_0x8d1e9a92' from Dingo.<br/>
		/// I_type_0x6ecb0bbf?: '_type_0x6ecb0bbf' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RegionWeightsUnion(I_type_0x8d1e9a92?, I_type_0x6ecb0bbf?);

		/// <remarks>
		/// RegionWeights: '_type_0x8d1e9a92' in Dingo, '_type_0x6ecb0bbf' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RegionWeightsUnion RegionWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
