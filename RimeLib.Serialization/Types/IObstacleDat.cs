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
	/// ObstacleDat, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IObstacleDat :
		IDataContainerPolicyAsset,
		IDataContainer
	{
		/// <remarks>
		/// ObstacleName: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		string ObstacleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserData: 'CustomObstacleData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		ICustomObstacleData? UserData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PenaltyMult: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 15.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float PenaltyMult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerMask: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 4294967295 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		uint LayerMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleBehavior: 'ObstacleBehavior' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Kingston, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		ObstacleBehavior ObstacleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleBlockageFlags: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 4294967295 in Beyond, DAI, Dingo, Dingo_1.0.32.5, Glacier, Kingston, Morrison, PVZGW3, Talladega, 65535 in Casablanca, Contact, Genesis, Incom, PVZGW1, PVZGW2, Pamplona, Walrus.<br/>
		/// </remarks>
		uint ObstacleBlockageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedDomainFlags: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint ExcludedDomainFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// obstacleBehavior: 'ObstacleBehavior' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		ObstacleBehavior obstacleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
