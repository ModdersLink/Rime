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
	/// BFUIVehicleInstanceObjectEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIVehicleInstanceObjectEntityData :
		IEntityData
	{
		/// <remarks>
		/// StaticVehicleKit: 'BFUIVehicleKitStruct' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { VehicleClassGuid: "00000000-0000-0000-0000-000000000000", VehicleKitGuid: "00000000-0000-0000-0000-000000000000" } in Casablanca.<br/>
		/// </remarks>
		IBFUIVehicleKitStruct StaticVehicleKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
