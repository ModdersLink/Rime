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
	/// SoldierSoundComponentData, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierSoundComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// AntTrajectory: 'LinearTransform' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform AntTrajectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBoneTransform: 'LinearTransform' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform AntBoneTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkVelocityThreshold: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WalkVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunVelocityThreshold: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.5 in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RunVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkPeriod: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.3 in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WalkPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunPeriod: 'Float32' in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.2 in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RunPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBoneOffset: 'Float32' in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AntBoneOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionImpulseMagnitudeThreshold: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 100.0 in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ExplosionImpulseMagnitudeThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingDistance: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 50.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float CullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierSoundBinding' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Incom, Walrus, none in Whiteshark.<br/>
		/// Default: { FootplantingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		ISoldierSoundBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowWalkVelocityThreshold: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float SlowWalkVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowWalkPeriod: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.4 in Incom, Walrus.<br/>
		/// </remarks>
		float SlowWalkPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenToAnimationLODSignal: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ListenToAnimationLODSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
