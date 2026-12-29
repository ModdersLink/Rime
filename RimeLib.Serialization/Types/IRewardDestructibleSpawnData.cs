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
	/// RewardDestructibleSpawnData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IRewardDestructibleSpawnData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SpawnTypes: 'RewardSpawnType[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IRewardSpawnType> SpawnTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnerWeight: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float SpawnerWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnCost: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float SpawnCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifficultyInclusionLevel: 'Difficulty' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 5 in PVZGW1, 4 in PVZGW2.<br/>
		/// </remarks>
		Difficulty DifficultyInclusionLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailTombstoneData: 'AIDestructibleSpawnData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IAIDestructibleSpawnData? FailTombstoneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForSpawnerCreation: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: true in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool WaitForSpawnerCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
