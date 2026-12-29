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
	/// SpawnPointCloudData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of ProcessorData.EvaluatorInput: 1 in Beyond, Casablanca, Contact, DAI, Dingo, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISpawnPointCloudData :
		IProcessorData
	{
		/// <remarks>
		/// ExternalRotationAndScale: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool ExternalRotationAndScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
