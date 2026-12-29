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
	/// PVZSpawningAnimationSignalEntityData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZSpawningAnimationSignalEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'PVZSpawningAnimationSignalBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { IsSpawning: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawningTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZSpawningAnimationSignalBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float SpawnTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
