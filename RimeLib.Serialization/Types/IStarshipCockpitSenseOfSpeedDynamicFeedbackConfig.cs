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
	/// StarshipCockpitSenseOfSpeedDynamicFeedbackConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipCockpitSenseOfSpeedDynamicFeedbackConfig :
		IStarshipCockpitFeedbackBaseConfig
	{
		/// <remarks>
		/// DynamicSenseOfSpeedEffects: 'CockpitDynamicSenseOfSpeedEffect[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICockpitDynamicSenseOfSpeedEffect> DynamicSenseOfSpeedEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseOfSpeedAffectorsAppliedOnSpawn: 'AffectorAsset[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IAffectorAsset?> SenseOfSpeedAffectorsAppliedOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
