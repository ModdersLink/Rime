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
	/// TelemetrySdkPinVehicleSpawnEvent, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinVehicleSpawnEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// veh_loc: 'Vec3' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Dingo, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 veh_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// team_id: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string team_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// spawn_region: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		string spawn_region
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_instance_id: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string veh_instance_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_id: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string veh_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_type: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string veh_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_loadout: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString veh_loadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_lev: 'Int32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		int veh_lev
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint rdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
