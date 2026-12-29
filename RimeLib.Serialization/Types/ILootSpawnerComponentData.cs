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
	/// LootSpawnerComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILootSpawnerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// LootSpawnGenData: 'LootSpawnGenData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LootGenData: null, AttachTargetType: 1, LootGenSource: 0, UsePriorities: false, RandomizeSpawnPoints: true, SortItemsByRarity: false } in Glacier.<br/>
		/// </remarks>
		ILootSpawnGenData LootSpawnGenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPointSource: 'SpawnPointSource' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		SpawnPointSource SpawnPointSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootCountThreshold: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		int LootCountThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
