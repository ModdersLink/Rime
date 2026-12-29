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
	/// AutoObstacleTune, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IAutoObstacleTune :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// obstacleBlockageFlags: 'UInt32' in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Default: 4294967295 in Beyond, DAI, Morrison, PVZGW3, Talladega, 255 in Casablanca, Contact, Genesis, Incom, Jupiter, PVZGW2, Pamplona, Walrus.<br/>
		/// </remarks>
		uint obstacleBlockageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// delay: 'Float32' in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Default: 0.5 in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// autoCreateObstacle: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		bool autoCreateObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// autoDisableRepulsor: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool autoDisableRepulsor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleBlockageFlags: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		uint ObstacleBlockageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// obstacleDat: 'ObstacleDat' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IObstacleDat? obstacleDat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
