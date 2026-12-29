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
	/// LandingGearLogicData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILandingGearLogicData :
		IDataContainer
	{
		/// <remarks>
		/// RetractCondition: 'LandingGearConditionData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in NFS12, Venice.<br/>
		/// Default: { Angle: 0.0, Height: 0.0, Velocity: 0.0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden26, Talladega, { Height: 0.0, Velocity: 0.0, Angle: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Velocity: 0.0, Height: 0.0, Angle: 0.0 } in Dingo_1.0.32.5, { Angle: 0.0, Velocity: 0.0, Height: 0.0 } in Morrison, Roboto.<br/>
		/// </remarks>
		ILandingGearConditionData RetractCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployCondition: 'LandingGearConditionData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in NFS12, Venice.<br/>
		/// Default: { Angle: 0.0, Height: 0.0, Velocity: 0.0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden26, Talladega, { Height: 0.0, Velocity: 0.0, Angle: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Velocity: 0.0, Height: 0.0, Angle: 0.0 } in Dingo_1.0.32.5, { Angle: 0.0, Velocity: 0.0, Height: 0.0 } in Morrison, Roboto.<br/>
		/// </remarks>
		ILandingGearConditionData DeployCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9fdd50f9: 'LandingGearConditionData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Height: 0.0, Velocity: 0.0, Angle: 0.0 } in Dingo.<br/>
		/// </remarks>
		ILandingGearConditionData _field_0x9fdd50f9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4489c436: 'LandingGearConditionData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Height: 0.0, Velocity: 0.0, Angle: 0.0 } in Dingo.<br/>
		/// </remarks>
		ILandingGearConditionData _field_0x4489c436
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
