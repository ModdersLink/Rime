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
	/// AnimationTurretRotationComponentData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAnimationTurretRotationComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// Rotations: 'TurretRotationInfo[]' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ITurretRotationInfo> Rotations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierBaseIndex: 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int SoldierBaseIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnifiedBaseIndex: 'Boolean' in Casablanca, Kingston, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Kingston, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool UnifiedBaseIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVehicleWorldTransform: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseVehicleWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputWorldTransform: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OutputWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationAxis: 'RotationAxis' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		RotationAxis RotationAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRotation: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 180.0 in NFS12.<br/>
		/// </remarks>
		float MaxRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRotation: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -180.0 in NFS12.<br/>
		/// </remarks>
		float MinRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseOffset: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float PhaseOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertRotation: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool InvertRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
