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
	/// VehicleContainer, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface IVehicleContainer
	{
		/// <remarks>
		/// Vehicle: 'RaceVehicleReference' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IRaceVehicleReference? Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleTags: 'VehicleTag[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVehicleTag?> VehicleTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
