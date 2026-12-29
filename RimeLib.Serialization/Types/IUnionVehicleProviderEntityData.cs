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
	/// UnionVehicleProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// Default of CustomVehicleProviderEntityData.FilterType: 1 in Roboto.<br/>
	/// </remarks>
	public interface IUnionVehicleProviderEntityData :
		IVehicleProviderEntityData,
		ICustomVehicleProviderEntityData
	{
		/// <remarks>
		/// VehicleTags: 'VehicleTag[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		new IList<IVehicleTag?> VehicleTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
