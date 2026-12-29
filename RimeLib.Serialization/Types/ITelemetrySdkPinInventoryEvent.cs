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
	/// TelemetrySdkPinInventoryEvent, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinInventoryEvent :
		ITelemetrySDKPinEvent
	{
		/// <summary>
		/// The type of TelemetrySdkPinInventoryEvent.playerid, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union playeridUnion(IRawJsonString, string);

		/// <summary>
		/// The type of TelemetrySdkPinInventoryEvent.assets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRawJsonString: 'RawJsonString' from Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// string: 'CString' from Contact, PVZGW2.<br/>
		/// </remarks>
		public union assetsUnion(IRawJsonString, string);

		/// <remarks>
		/// playerid: 'RawJsonString' in Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		playeridUnion playerid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// assets: 'RawJsonString' in Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, 'CString' in Contact, PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus, LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus, "" in Contact, PVZGW2.<br/>
		/// </remarks>
		assetsUnion assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// inventory: 'CString' in Contact, PVZGW2.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: "" in Contact, PVZGW2.<br/>
		/// </remarks>
		string inventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'RawJsonString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { RawJson: "" } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IRawJsonString PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Assets: 'RawJsonString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { RawJson: "" } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IRawJsonString Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
