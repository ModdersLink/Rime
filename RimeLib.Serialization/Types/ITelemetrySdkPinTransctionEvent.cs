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
	/// TelemetrySdkPinTransctionEvent, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinTransctionEvent :
		ITelemetrySDKPinEvent
	{
		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.asset_out, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union asset_outUnion(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.bal1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union bal1Union(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.party2id, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union party2idUnion(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.party1id, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union party1idUnion(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.bal2, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union bal2Union(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinTransctionEvent.asset_in, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union asset_inUnion(IRawJsonString, string);

		/// <remarks>
		/// asset_out: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		asset_outUnion asset_out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// bal1: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		bal1Union bal1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// code: 'CString' in Beyond, Casablanca, Contact, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Incom, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// party2id: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in PVZGW2.<br/>
		/// </remarks>
		party2idUnion party2id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// txid: 'CString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string txid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// party1id: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		party1idUnion party1id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sub_type: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Morrison, PVZGW3.<br/>
		/// </remarks>
		string sub_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// source: 'CString' in Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _meta: 'RawJsonString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IRawJsonString _meta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// bal2: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in PVZGW2.<br/>
		/// </remarks>
		bal2Union bal2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// revenue_model: 'CString' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string revenue_model
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status_code: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		string status_code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// asset_in: 'RawJsonString' in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		asset_inUnion asset_in
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// transaction: 'CString' in Contact, PVZGW2.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: "" in Contact, PVZGW2.<br/>
		/// </remarks>
		string transaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2e9630ca: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x2e9630ca
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5a945d3: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xb5a945d3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x17188691: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0x17188691
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Code: 'CString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string Code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xac8574d4: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xac8574d4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf57f0ebf: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xf57f0ebf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xeaf5a8fb: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0xeaf5a8fb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2725900a: 'RawJsonString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawJson: "" } in Dingo.<br/>
		/// </remarks>
		IRawJsonString _field_0x2725900a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xeb05ffa4: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xeb05ffa4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Source: 'CString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
