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
	/// BFUIVehicleCollectionConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIVehicleCollectionConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// VehicleCollectionCategories: 'BFUIVehicleCollectionCategory[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIVehicleCollectionCategory> VehicleCollectionCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCollection: 'BFUIVehicleCollection[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIVehicleCollection> VehicleCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
