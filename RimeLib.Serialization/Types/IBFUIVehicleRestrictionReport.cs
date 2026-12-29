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
	/// BFUIVehicleRestrictionReport, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIVehicleRestrictionReport :
		IDataContainer
	{
		/// <remarks>
		/// VehicleRestrictionReport: 'BFUIVehicleRestrictionInfo[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IBFUIVehicleRestrictionInfo?> VehicleRestrictionReport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
