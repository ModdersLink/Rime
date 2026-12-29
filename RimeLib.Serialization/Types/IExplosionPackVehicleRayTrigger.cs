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
	/// ExplosionPackVehicleRayTrigger, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IExplosionPackVehicleRayTrigger :
		IExplosionPackTrigger
	{
		/// <remarks>
		/// ActivationDelay: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ActivationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distance: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 10.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 1.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.1, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTriggerOnFriendlies: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ForceTriggerOnFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreVehicleSpeed: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IgnoreVehicleSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDetailedCollisionCheck: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseDetailedCollisionCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
