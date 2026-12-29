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
	/// RegulatedSteering, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRegulatedSteering :
		IDataContainer
	{
		/// <remarks>
		/// PID: 'PID' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus, none in Incom.<br/>
		/// Default: { MaxDTerm: 1.0, P: 0.02, MaxITerm: 1.0, MaxError: 45.0, MaxSumError: 45.0, I: 0.01, D: 0.01, MaxPTerm: 1.0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Casablanca, Contact, Pamplona, Tunguska, Walrus, Whiteshark, { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxSumError: 45.0 } in DAI, Genesis, Havana, PVZGW1, PVZGW2, Warsaw, { _field_0xd21612e2: 1.0, D: 0.01, _field_0xcdc29bbf: 1.0, _field_0xd1736bb6: 45.0, I: 0.01, P: 0.02, _field_0x2f1fcc24: 1.0, _field_0x7e3793bf: 45.0 } in Dingo, { MaxITerm: 1.0, MaxError: 45.0, MaxPTerm: 1.0, D: 0.01, P: 0.02, MaxSumError: 45.0, I: 0.01, MaxDTerm: 1.0 } in Dingo_1.0.32.5, { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom, { MaxDTerm: 1.0, D: 0.01, MaxITerm: 1.0, MaxSumError: 45.0, MaxError: 45.0, I: 0.01, MaxPTerm: 1.0, P: 0.02 } in Morrison, { I: 0.01, MaxError: 45.0, P: 0.02, D: 0.01, MaxITerm: 1.0, MaxPTerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in PVZGW3, { D: 0.01, I: 0.01, MaxPTerm: 1.0, MaxITerm: 1.0, MaxSumError: 45.0, MaxError: 45.0, MaxDTerm: 1.0, P: 0.02 } in Roboto.<br/>
		/// </remarks>
		IPID PID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
