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
	/// PVZTelemetrySdkPinPlayerGestureEvent, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZTelemetrySdkPinPlayerGestureEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// gestures_equipped: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString gestures_equipped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gestures_owned: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString gestures_owned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_dir: 'Vec3' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec3 p_dir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_loc: 'Vec3' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec3 p_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// p_class: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string p_class
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gesture_used: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string gesture_used
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// team_id: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string team_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
