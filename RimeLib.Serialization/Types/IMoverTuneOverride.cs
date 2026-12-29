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
	/// MoverTuneOverride, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.planLayer: -1 in Beyond.<br/>
	/// Default of MoverTune.speed: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.twitchLimit: -1.0 in Beyond, Contact.<br/>
	/// Default of MoverTune.maxFlockAccDist: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.pathAcc: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.flockAcc: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.startStopAcc: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.sidestepFraction: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.maxPathSharingPenalty: -1.0 in Beyond.<br/>
	/// Default of MoverTune.bulk: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.maxSpeedFraction: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.backpedalFraction: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.cruiseAcc: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of MoverTune.pathSharingPenalty: -1.0 in Beyond, Casablanca, Contact, DAI, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// Default of moverTune.maxSpeedFraction: -1.0 in Dingo.<br/>
	/// Default of moverTune._field_0xb73206b6: -1.0 in Dingo.<br/>
	/// Default of moverTune._field_0x53118934: -1.0 in Dingo.<br/>
	/// Default of moverTune.bulk: -1.0 in Dingo.<br/>
	/// Default of moverTune.pathSharingPenalty: -1.0 in Dingo.<br/>
	/// Default of moverTune.flockAcc: -1.0 in Dingo.<br/>
	/// Default of moverTune.sidestepFraction: -1.0 in Dingo.<br/>
	/// Default of moverTune.Speed: -1.0 in Dingo.<br/>
	/// Default of moverTune.backpedalFraction: -1.0 in Dingo.<br/>
	/// Default of moverTune.pathAcc: -1.0 in Dingo.<br/>
	/// Default of moverTune.cruiseAcc: -1.0 in Dingo.<br/>
	/// Default of MoverTune.Speed: -1.0 in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMoverTuneOverride :
		IMoverTune,
		ImoverTune
	{
		/// <remarks>
		/// OverrideAreaUsage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool OverrideAreaUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideLinkUsage: 'Boolean' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: false in Beyond, Contact.<br/>
		/// </remarks>
		bool OverrideLinkUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
