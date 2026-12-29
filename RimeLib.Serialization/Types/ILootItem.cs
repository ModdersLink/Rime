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
	/// LootItem, declared in Casablanca, Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur.<br/>
	/// </remarks>
	public interface ILootItem :
		ILootBase,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LootPickup: 'PrefabBlueprint' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPrefabBlueprint? LootPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeInGamemodes: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> ExcludeInGamemodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemBlueprintHash: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint ItemBlueprintHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootItemType: 'LootItemType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		LootItemType LootItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowMapPOI: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool ShowMapPOI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
