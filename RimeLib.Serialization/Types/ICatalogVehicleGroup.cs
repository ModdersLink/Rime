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
	/// CatalogVehicleGroup, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICatalogVehicleGroup :
		ICatalogItemGroup
	{
		/// <remarks>
		/// Vehicles: 'CatalogVehicleItemData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ICatalogVehicleItemData?> Vehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
