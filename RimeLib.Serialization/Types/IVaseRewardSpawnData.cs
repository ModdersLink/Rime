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
	/// VaseRewardSpawnData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IVaseRewardSpawnData
	{
		/// <remarks>
		/// RewardSpawn: 'RewardSpawnData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { type: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRewardSpawnData RewardSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'Int32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amount: 'Int32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int Amount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
