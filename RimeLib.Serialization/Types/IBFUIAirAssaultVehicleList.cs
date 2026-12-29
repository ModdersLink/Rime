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
	/// BFUIAirAssaultVehicleList, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IBFUIAirAssaultVehicleList :
		IDataContainer
	{
		/// <remarks>
		/// Vehicles: 'BFUIAirAssaultVehicleObject[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IBFUIAirAssaultVehicleObject?> Vehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
