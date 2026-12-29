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
	/// TransactionalTelemetryStreamFormat, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITransactionalTelemetryStreamFormat :
		ITelemetryStreamFormat
	{
		/// <remarks>
		/// TransactionMode: 'TelemetryTransactionMode' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		TelemetryTransactionMode TransactionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Autocommit: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		bool Autocommit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
