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
	/// IKComponentData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IIKComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// IKData: 'HIKData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { Resist: 0.0, ReachT: 1.0, ReachR: 1.0, Pull: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { ReachT: 1.0, ReachR: 1.0, Pull: 0.0, Resist: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { _field_0xe1c2f97a: 1.0, _field_0xc2b766f8: 1.0, _field_0x4923bf1e: 0.0, _field_0x33fd0f92: 0.0 } in Dingo, { ReachR: 1.0, Pull: 0.0, ReachT: 1.0, Resist: 0.0 } in Dingo_1.0.32.5, { ReachR: 1.0, Resist: 0.0, Pull: 0.0, ReachT: 1.0 } in Morrison, { Resist: 0.0, ReachR: 1.0, Pull: 0.0, ReachT: 1.0 } in Roboto.<br/>
		/// </remarks>
		IHIKData IKData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IKEffector: 'IKEffectorEnum' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IKEffectorEnum IKEffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chains: 'IKChain[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IIKChain> Chains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
