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
	/// VehicleSettings, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVehicleSettings :
		IDataContainer
	{
		/// <remarks>
		/// MoveSettings: 'MoveSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMoveSettings? MoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToVehicle: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 20.0 in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DistanceToVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceVehicleToHuman: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 10.0 in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DistanceVehicleToHuman
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
