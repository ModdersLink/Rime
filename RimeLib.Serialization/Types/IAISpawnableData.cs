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
	/// AISpawnableData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Class in PVZGW2.<br/>
	/// </remarks>
	public interface IAISpawnableData :
		IConsumableSpawnerData
	{
		/// <remarks>
		/// AISpawn: 'AISpawnData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IAISpawnData? AISpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Consumable: 'BoostData' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		new IBoostData? Consumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
