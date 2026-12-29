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
	/// UIFactionVehicleInformation, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IUIFactionVehicleInformation
	{
		/// <remarks>
		/// FactionString: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string FactionString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleHash: 'UInt32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		uint VehicleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeatList: 'UIVehiclePackageSeatList' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// Default: { Seats: null } in Tunguska.<br/>
		/// </remarks>
		IUIVehiclePackageSeatList SeatList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
