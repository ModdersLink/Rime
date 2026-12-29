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
	/// WeaponAnimationConfigurationModifier, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponAnimationConfigurationModifier :
		IWeaponModifierBase
	{
		/// <remarks>
		/// AnimatedFireType: 'AnimatedFireEnum' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		AnimatedFireEnum AnimatedFireType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAnimationConfigurationModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponAnimationConfigurationModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInOutMeshTransitionFactors: 'Float32[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<float> ZoomInOutMeshTransitionFactors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationConfiguration: 'AnimationConfigurationData' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: { ShootModuleData: { TriggerDipAfterTime: 1.0, MinShootingWeight: 1.0, ShootingWeightStartTime: 0.0, MaxTimeVal: 3.0, ScaleReturnSpeed: 1.5 }, SupportedShootingData: null, ReloadModuleData: null, WeaponOffsetModuleData: null, WeaponSpeedModuleData: null } in NFS12, { ShootModuleData: { ZoomedKickbackFactor: 1.0 }, WeaponOffsetModuleData: null, WeaponSpeedModuleData: null } in Venice.<br/>
		/// </remarks>
		IAnimationConfigurationData AnimationConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
