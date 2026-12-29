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
	/// DingoMorphBlendNodeData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoMorphBlendNodeData :
		IDingoMorphNodeData
	{
		/// <summary>
		/// The type of DingoMorphBlendNodeData.RegionWeights, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x5ffcd4e9?: '_type_0x5ffcd4e9' from Dingo.<br/>
		/// I_type_0x828711ae?: '_type_0x828711ae' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RegionWeightsUnion(I_type_0x5ffcd4e9?, I_type_0x828711ae?);

		/// <remarks>
		/// RegionWeights: '_type_0x5ffcd4e9' in Dingo, '_type_0x828711ae' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RegionWeightsUnion RegionWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendConfiguration: 'DingoMorphBlendConfigurationAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoMorphBlendConfigurationAsset? BlendConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetData: 'DingoMorphTargetData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoMorphTargetData? TargetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputResultData: 'DingoMorphBlendData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoMorphBlendData? InputResultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputResultData: 'DingoMorphBlendData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoMorphBlendData? OutputResultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
