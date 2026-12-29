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
	/// UIHealthBarCreatureDisplayStrengthDataAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIHealthBarCreatureDisplayStrengthDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CreatureDisplayRanks: 'UIHealthBarCreatureDisplayRankEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIHealthBarCreatureDisplayRankEntry> CreatureDisplayRanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureDisplayStrengths: 'UIHealthBarCreatureDisplayStrengthEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIHealthBarCreatureDisplayStrengthEntry> CreatureDisplayStrengths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinNonZeroPercent: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.05 in Morrison.<br/>
		/// </remarks>
		float MinNonZeroPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleMinNonZeroPercentByLowestWidth: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ScaleMinNonZeroPercentByLowestWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
