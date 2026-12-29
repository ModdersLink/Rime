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
	/// TelemetrySdkPinNpcDeathEvent, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinNpcDeathEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// k_dir: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 k_dir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_dir: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 v_dir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_loc: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 v_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_loc: 'Vec3' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 k_loc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_buff: 'CString[]' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<string> v_buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_buff: 'CString[]' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<string> k_buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_weap: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string k_weap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_id: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cause: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string cause
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_type: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string k_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_id: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string k_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_weap: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_weap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_team_id: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_team_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_class: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string k_class
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_weapon: 'CString' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Talladega, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		string v_weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_state: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string k_state
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_state: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_state
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_class: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_class
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_type: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string v_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		uint FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		uint rdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		uint gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_lifetime: 'UInt32' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		uint k_lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_lifetime: 'UInt32' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		uint v_lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// is_vads: 'Boolean' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		bool is_vads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// is_kads: 'Boolean' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		bool is_kads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_veh_id: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string k_veh_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x31ac2197: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x31ac2197
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1f8d1e33: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x1f8d1e33
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x174e00e5: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x174e00e5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x959da1d4: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x959da1d4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x666aed88: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x666aed88
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x687f8fde: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0x687f8fde
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf6ba6a68: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xf6ba6a68
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfb4eed15: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xfb4eed15
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc4e43c68: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xc4e43c68
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc5e7ea2b: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xc5e7ea2b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x88a97d06: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x88a97d06
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x55d30057: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x55d30057
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x095f5ac7: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x095f5ac7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x14d7c1d1: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x14d7c1d1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x316d8b74: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x316d8b74
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x346f3322: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x346f3322
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x46f49729: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0x46f49729
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb40c1c0a: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xb40c1c0a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xad963ea3: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xad963ea3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0dc8b69c: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x0dc8b69c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc3c21dd4: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xc3c21dd4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xab5a98f2: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xab5a98f2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x719f4e3b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x719f4e3b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// k_attr: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString k_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// round_attr: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString round_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// npc_id: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string npc_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// v_play_state: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string v_play_state
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
