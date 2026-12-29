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
	/// RadiusData, declared in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IRadiusData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// innerCushion: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.09 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float innerCushion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// radius: 'Float32' in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Default: 0.45 in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// outerCushion: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.09 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float outerCushion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.45 in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
