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
	/// SimpleMovementActionBaseData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISimpleMovementActionBaseData :
		IMovementActionData
	{
		/// <remarks>
		/// StartTimeInfo: 'SimpleMovementActionTimeData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in NFS12, Venice.<br/>
		/// Default: { Time: 0.5, MaxVariation: 0.0 } in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { MaxVariation: 0.0, Time: 0.5 } in Morrison, Roboto.<br/>
		/// </remarks>
		ISimpleMovementActionTimeData StartTimeInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunTimeInfo: 'SimpleMovementActionTimeData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in NFS12, Venice.<br/>
		/// Default: { Time: 0.5, MaxVariation: 0.0 } in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { MaxVariation: 0.0, Time: 0.5 } in Morrison, Roboto.<br/>
		/// </remarks>
		ISimpleMovementActionTimeData RunTimeInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7b930b7a: 'SimpleMovementActionTimeData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Time: 0.5, MaxVariation: 0.0 } in Dingo.<br/>
		/// </remarks>
		ISimpleMovementActionTimeData _field_0x7b930b7a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xba2a45fc: 'SimpleMovementActionTimeData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Time: 0.5, MaxVariation: 0.0 } in Dingo.<br/>
		/// </remarks>
		ISimpleMovementActionTimeData _field_0xba2a45fc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
