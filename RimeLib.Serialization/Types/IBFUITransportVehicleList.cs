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
	/// BFUITransportVehicleList, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUITransportVehicleList :
		IDataContainer
	{
		/// <remarks>
		/// Vehicles: 'BFUITransportVehicle[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IBFUITransportVehicle?> Vehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
