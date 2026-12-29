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
	/// TelemetrySdkPinPlayerEquipEvent, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinPlayerEquipEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// pgid: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string pgid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// loadout: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString loadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// prev_loadout: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString prev_loadout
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
		/// rdur: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint rdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// equip_type: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// </remarks>
		string equip_type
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
		/// object_id: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string object_id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// object_type: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string object_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
