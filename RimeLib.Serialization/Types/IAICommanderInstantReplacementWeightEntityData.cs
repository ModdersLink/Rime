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
	/// AICommanderInstantReplacementWeightEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAICommanderInstantReplacementWeightEntityData :
		IAICommanderWeightEntityData
	{
		/// <remarks>
		/// MaxDistanceFromLastOrder: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat MaxDistanceFromLastOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightWhenThereIsEnemyPresence: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt WeightWhenThereIsEnemyPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightWhenThereIsNoEnemyPresence: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt WeightWhenThereIsNoEnemyPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerPresenceTracker: 'AICommanderPlayerPresenceTrackerWrt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAICommanderPlayerPresenceTrackerWrt? PlayerPresenceTracker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
