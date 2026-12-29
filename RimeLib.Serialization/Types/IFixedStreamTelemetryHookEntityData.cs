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
	/// FixedStreamTelemetryHookEntityData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IFixedStreamTelemetryHookEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamId: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint StreamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stream: 'FixedEventStreamData' in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IFixedEventStreamData? Stream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mod: 'CString' in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, FC25, Incom, PVZGW2, PVZGW3, Walrus, none in FC26.<br/>
		/// Default: "" in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// grp: 'CString' in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, FC25, Incom, PVZGW2, PVZGW3, Walrus, none in FC26.<br/>
		/// Default: "" in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string grp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// subgrp: 'CString' in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, FC25, Incom, PVZGW2, PVZGW3, Walrus, none in FC26.<br/>
		/// Default: "" in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string subgrp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTelemetrySdk3EventFields: 'Boolean' in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, FC25, Incom, PVZGW2, PVZGW3, Walrus, Blittable in FC26.<br/>
		/// Default: false in Casablanca, Contact, FC25, FC26, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool HasTelemetrySdk3EventFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
