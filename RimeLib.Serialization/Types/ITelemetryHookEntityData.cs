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
	/// TelemetryHookEntityData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ITelemetryHookEntityData :
		IEntityData
	{
		/// <remarks>
		/// Transports: 'TelemetryTransportData[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ITelemetryTransportData?> Transports
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Params: 'TelemetryParameterDataProperty[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ITelemetryParameterDataProperty> Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// grp: 'CString' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Genesis, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		string grp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mod: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Genesis, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		string mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// subgrp: 'CString' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Genesis, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, none in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		string subgrp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, FC25, Genesis, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbb24b3bf: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0xbb24b3bf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4b36a160: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x4b36a160
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
