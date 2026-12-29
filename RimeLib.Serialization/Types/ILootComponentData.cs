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
	/// LootComponentData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ILootComponentData :
		IGameComponentData,
		IBaseLootComponentData
	{
		/// <summary>
		/// The type of LootComponentData.Loot, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILootDropObject?: 'LootDropObject' from Contact.<br/>
		/// IBaseLootData?: 'BaseLootData' from DAI.<br/>
		/// </remarks>
		public union LootUnion(ILootDropObject?, IBaseLootData?);

		/// <remarks>
		/// LootPrefab: 'SpatialPrefabBlueprint' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? LootPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loot: 'LootDropObject' in Contact, 'BaseLootData' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		LootUnion Loot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
