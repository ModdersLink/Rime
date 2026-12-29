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
	/// BFUIVehicleCollectionCategory, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIVehicleCollectionCategory
	{
		/// <remarks>
		/// VehicleCollectionCategoryData: 'BFUIVehicleCollectionCategoryData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CategoryLogo: null, CategoryNameSid: null, VehicleCollectionType: 4 } in Glacier.<br/>
		/// </remarks>
		IBFUIVehicleCollectionCategoryData VehicleCollectionCategoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCollectionS: 'BFUIVehicleCollection[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIVehicleCollection> VehicleCollectionS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
