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
	/// SquadCallinInstantSpawnData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of SquadCallinBaseData.CallinType: 5 in Casablanca.<br/>
	/// Default of SquadCallinBaseData.HaveLaunchPosition: false in Casablanca.<br/>
	/// Default of SquadItemBase.ReservationTimeout: 5.0 in Casablanca.<br/>
	/// Default of SquadItemBase.TimeToLive: 60.0 in Casablanca.<br/>
	/// Default of SquadItemBase.RequiresTargeting: false in Casablanca.<br/>
	/// </remarks>
	public interface ISquadCallinInstantSpawnData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// AssetPrefab: 'PrefabBlueprint' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPrefabBlueprint? AssetPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
