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
	/// PVZSoldierHealthComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZSoldierHealthComponentData :
		ISoldierHealthComponentData
	{
		/// <remarks>
		/// SpawnRestrictedInput: 'PVZSoldierHealthComponentInputRestrictionAsset' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IPVZSoldierHealthComponentInputRestrictionAsset? SpawnRestrictedInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealHealth: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1.0 in PVZGW1.<br/>
		/// </remarks>
		float MaxHealHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveMultiplier: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.5 in PVZGW1.<br/>
		/// </remarks>
		float ReviveMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthScaleThresholds: 'HealthScaleThreshold[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IHealthScaleThreshold> HealthScaleThresholds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
