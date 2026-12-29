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
	/// PVZAirStrikeActionData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// Default of PVZCommanderActionBaseData.ActionType: 3 in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZAirStrikeActionData :
		IPVZCommanderActionBaseData
	{
		/// <remarks>
		/// LaunchTransform: 'LinearTransform' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		ILinearTransform LaunchTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectile: 'ProjectileBlueprint' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IProjectileBlueprint? Projectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialSpeed: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 20.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float InitialSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
