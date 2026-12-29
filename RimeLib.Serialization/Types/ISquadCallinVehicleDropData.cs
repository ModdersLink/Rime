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
	/// SquadCallinVehicleDropData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of SquadCallinBaseData.CallinType: 3 in Casablanca.<br/>
	/// Default of SquadCallinBaseData.HaveLaunchPosition: false in Casablanca.<br/>
	/// Default of SquadItemBase.TimeToLive: 60.0 in Casablanca.<br/>
	/// Default of SquadItemBase.ExternalOwnershipOfCreatedPrefab: true in Casablanca.<br/>
	/// </remarks>
	public interface ISquadCallinVehicleDropData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// VehiclePrefabBlueprint: 'PrefabBlueprint' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPrefabBlueprint? VehiclePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAltitude: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 300.0 in Casablanca.<br/>
		/// </remarks>
		float SpawnAltitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
