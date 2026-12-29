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
	/// VehiclePickupEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IVehiclePickupEntityData :
		IPickupEntityData
	{
		/// <remarks>
		/// VehicleItemTag: 'ItemTagId' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemTagId? VehicleItemTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwappingTime: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float SwappingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
