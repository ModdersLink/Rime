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
	/// DamageToVehicleEvent, declared in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDamageToVehicleEvent :
		IMetricEvent
	{
		/// <remarks>
		/// VehicleName: 'CString' in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string VehicleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponName: 'CString' in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string WeaponName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageAmount: 'Float32' in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float DamageAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
