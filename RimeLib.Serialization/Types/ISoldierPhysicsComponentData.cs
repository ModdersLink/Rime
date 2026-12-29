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
	/// SoldierPhysicsComponentData, declared in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierPhysicsComponentData :
		ICharacterMasterPhysicsComponentData
	{
		/// <remarks>
		/// RadiusToPredictCollisionOnCharacters: 'Float32' in Casablanca, Contact, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RadiusToPredictCollisionOnCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityTrackerData: 'ProximityTrackerData' in Casablanca, Contact, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IProximityTrackerData? ProximityTrackerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
