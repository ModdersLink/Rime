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
	/// TelemetrySdkPinGameEndEvent, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinGameEndEvent :
		ITelemetrySDKPinEvent
	{
		/// <summary>
		/// The type of TelemetrySdkPinGameEndEvent.cdur, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// long: 'Int64' from Walrus.<br/>
		/// </remarks>
		public union cdurUnion(uint, long);

		/// <summary>
		/// The type of TelemetrySdkPinGameEndEvent.sdur, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// long: 'Int64' from Incom, PVZGW2, Walrus.<br/>
		/// </remarks>
		public union sdurUnion(uint, long);

		/// <summary>
		/// The type of TelemetrySdkPinGameEndEvent.gdur, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// long: 'Int64' from Incom, Walrus.<br/>
		/// </remarks>
		public union gdurUnion(uint, long);

		/// <summary>
		/// The type of TelemetrySdkPinGameEndEvent.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// uint: 'UInt32' from Walrus.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(ushort, uint);

		/// <remarks>
		/// player_stats: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString player_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// end_reason: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string end_reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// class_attr: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		IRawJsonString class_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status_code: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string status_code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// character_attr: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		IRawJsonString character_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_attr: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		IRawJsonString game_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// teams_stats: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString teams_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, 'Int64' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		cdurUnion cdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, 'Int64' in Incom, PVZGW2, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		sdurUnion sdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, 'Int64' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		gdurUnion gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_end: 'CString' in Contact, PVZGW2.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: "" in Contact, PVZGW2.<br/>
		/// </remarks>
		string game_end
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'CString' in Contact, PVZGW2, Walrus.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2, Walrus.<br/>
		/// Default: "" in Contact, PVZGW2, Walrus.<br/>
		/// </remarks>
		string type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mode: 'CString' in Contact, PVZGW2, Walrus.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2, Walrus.<br/>
		/// Default: "" in Contact, PVZGW2, Walrus.<br/>
		/// </remarks>
		string mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1ac789f3: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0x1ac789f3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xecfe4192: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xecfe4192
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xab8f89ab: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xab8f89ab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// equip_meta: 'RawJsonString' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IRawJsonString equip_meta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// source: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// instance_id: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string instance_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mid: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string mid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// goid: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string goid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// constraint_status: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString constraint_status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mission_status: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString mission_status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// items_initialized: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString items_initialized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// achievement: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString achievement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// asset_gained: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString asset_gained
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// asset_used: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString asset_used
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// asset_balance: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString asset_balance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// weapon_stats: 'RawJsonString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { RawJson: "" } in Walrus.<br/>
		/// </remarks>
		IRawJsonString weapon_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
