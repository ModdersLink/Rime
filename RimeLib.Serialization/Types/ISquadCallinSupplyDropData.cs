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
	/// SquadCallinSupplyDropData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of SquadCallinBaseData.CallinType: 2 in Casablanca.<br/>
	/// Default of SquadCallinBaseData.HaveLaunchPosition: false in Casablanca.<br/>
	/// Default of SquadItemBase.ExternalOwnershipOfCreatedPrefab: true in Casablanca.<br/>
	/// </remarks>
	public interface ISquadCallinSupplyDropData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// CratePrefabBlueprint: 'PrefabBlueprint' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPrefabBlueprint? CratePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrateActiveTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 60.0 in Casablanca.<br/>
		/// </remarks>
		float CrateActiveTime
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
