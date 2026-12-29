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
	/// TelemetrySdkPinVehicleInteractEvent, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinVehicleInteractEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// gdur: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rdur: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint rdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_loc: 'Vec3' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IVec3 veh_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_loc: 'Vec3' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IVec3 p_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_dir: 'Vec3' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IVec3 p_dir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_dur: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint veh_dur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_id: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string veh_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_guid: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string veh_guid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// action: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_maxfuel: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float veh_maxfuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_fuel: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float veh_fuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// veh_type: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string veh_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_team_id: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string p_team_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// custom: 'RawJsonString' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { RawJson: "" } in Incom, Walrus.<br/>
		/// </remarks>
		IRawJsonString custom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
