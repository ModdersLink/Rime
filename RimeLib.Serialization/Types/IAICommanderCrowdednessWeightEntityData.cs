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
	/// AICommanderCrowdednessWeightEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAICommanderCrowdednessWeightEntityData :
		IAICommanderWeightEntityData
	{
		/// <remarks>
		/// WeightForLargeSquad: 'SquadSizeAndCrowdedWeights' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MaxWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 }, MaxSquadSize: { SettingReference: { Item: null }, FallbackValue: 0 }, MinWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 } } in Glacier.<br/>
		/// </remarks>
		ISquadSizeAndCrowdedWeights WeightForLargeSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightForSmallSquad: 'SquadSizeAndCrowdedWeights' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MaxWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 }, MaxSquadSize: { SettingReference: { Item: null }, FallbackValue: 0 }, MinWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 } } in Glacier.<br/>
		/// </remarks>
		ISquadSizeAndCrowdedWeights WeightForSmallSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightForMediumSquad: 'SquadSizeAndCrowdedWeights' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MaxWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 }, MaxSquadSize: { SettingReference: { Item: null }, FallbackValue: 0 }, MinWeightWhenCrowded: { SettingReference: { Item: null }, FallbackValue: 0 } } in Glacier.<br/>
		/// </remarks>
		ISquadSizeAndCrowdedWeights WeightForMediumSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
