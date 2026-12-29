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
	/// PVZArtilleryStrikeGrenadeEntityData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZArtilleryStrikeGrenadeEntityData :
		IGrenadeEntityData
	{
		/// <remarks>
		/// Speed: 'Vec3' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArtilleryShell: 'ProjectileBlueprint' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IProjectileBlueprint? ArtilleryShell
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadingShotDelay: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float LeadingShotDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadShotDamageMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.2 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float LeadShotDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrikeRadius: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 10.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float StrikeRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrikeSpeed: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 10.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float StrikeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrikeDelay: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float StrikeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnHeight: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 350.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float SpawnHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnDelay: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float SpawnDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfShells: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int NumberOfShells
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pattern: 'StrikePattern' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		StrikePattern Pattern
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrikeEffect: 'EffectBlueprint' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IEffectBlueprint? StrikeEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailToCallStrikeIfCallerDied: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool FailToCallStrikeIfCallerDied
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLeadingShot: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UseLeadingShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTrails: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EnableTrails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
