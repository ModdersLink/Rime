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
	/// VehiclePriceDataList, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IVehiclePriceDataList :
		IAsset
	{
		/// <remarks>
		/// VehiclePrices: 'VehiclePrice[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IVehiclePrice> VehiclePrices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
