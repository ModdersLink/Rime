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
	/// ReinforcementPrefabSpawnItemData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of SquadItemBase.TimeToLive: 31556926.0 in Glacier, Kingston.<br/>
	/// Default of SquadItemBase.StartCooldownAfterUse: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IReinforcementPrefabSpawnItemData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// AssetPrefab: 'PrefabBlueprint' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPrefabBlueprint? AssetPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationAsset: 'CustomizationAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ICustomizationAsset? CustomizationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAltitude: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 300.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SpawnAltitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
