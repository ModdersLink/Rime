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
	/// VehicleTraceData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVehicleTraceData
	{
		/// <remarks>
		/// booking: 'VehicleBookingData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Seating: { ClosestBookerPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, SeatCount: 0, EntryIndex: -1, BookingCount: 0, PassengerCount: 0, HasDriver: false, HasSquadmate: false, HasSameObjectiveAsDriver: false, HasHumanInVehicle: false }, ObjectivePosition: { X: 0.0, Y: 0.0, Z: 0.0 }, SnappedObjectivePosition: { X: 0.0, Y: 0.0, Z: 0.0 }, EntryPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, VehiclePosition: { X: 0.0, Y: 0.0, Z: 0.0 }, VehicleId: 0, ExpiryTime: 0.0, Valid: false, Scripted: false } in Glacier, { VehiclePos: { X: 0.0, Y: 0.0, Z: 0.0 }, EntryPos: { X: 0.0, Y: 0.0, Z: 0.0 }, Valid: false } in Kingston.<br/>
		/// </remarks>
		IVehicleBookingData booking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiPosition: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 AiPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveQueries: 'VehicleQueryTraceData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IVehicleQueryTraceData> ActiveQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int SquadId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicle: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool InVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
