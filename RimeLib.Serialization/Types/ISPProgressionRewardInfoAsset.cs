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
	/// SPProgressionRewardInfoAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISPProgressionRewardInfoAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Rewards: 'SPProgressionRewardAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ISPProgressionRewardAsset?> Rewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collectibles: 'SPProgressionCollectibleAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ISPProgressionCollectibleAsset?> Collectibles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissionRewards: 'SPProgressionMissionRewardAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ISPProgressionMissionRewardAsset?> MissionRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
