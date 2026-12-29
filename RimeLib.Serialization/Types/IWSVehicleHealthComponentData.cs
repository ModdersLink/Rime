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
	/// WSVehicleHealthComponentData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSVehicleHealthComponentData :
		IControllableHealthComponentData
	{
		/// <remarks>
		/// MaxHealth: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 100.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalDamageThreshold: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float CriticalDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfDamageModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SelfDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionDamageModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ExplosionDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlasterDamageModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float BlasterDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealthModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxHealthModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepairAmount: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 10.0 in Incom, Walrus.<br/>
		/// </remarks>
		float RepairAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastHitTransformIsLocal: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LastHitTransformIsLocal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastHitTransformNoRotation: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LastHitTransformNoRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInflictorHitIndication: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableInflictorHitIndication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableVictimHitIndication: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableVictimHitIndication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendRemoteDamageHitsToInflictor: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool SendRemoteDamageHitsToInflictor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialHealthModifier: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float InitialHealthModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialDamageModifiers: 'SpecialDamageModifier[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<ISpecialDamageModifier> SpecialDamageModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDelayedCriticalState: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool UseDelayedCriticalState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCollisionDamageModifier: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool UseCollisionDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
