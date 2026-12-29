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
	/// SquadCallinDangerZoneData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of SquadCallinBaseData.CallinType: 4 in Casablanca.<br/>
	/// Default of SquadCallinBaseData.HaveLaunchPosition: false in Casablanca.<br/>
	/// Default of SquadItemBase.ExternalOwnershipOfCreatedPrefab: true in Casablanca.<br/>
	/// </remarks>
	public interface ISquadCallinDangerZoneData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// ZonePrefabBlueprint: 'PrefabBlueprint' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPrefabBlueprint? ZonePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneActiveTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 60.0 in Casablanca.<br/>
		/// </remarks>
		float ZoneActiveTime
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
