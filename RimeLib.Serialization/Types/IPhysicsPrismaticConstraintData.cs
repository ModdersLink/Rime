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
	/// PhysicsPrismaticConstraintData, declared in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IPhysicsPrismaticConstraintData :
		IPhysicsConstraintData
	{
		/// <remarks>
		/// MotorData: 'PhysicsPrismaticConstraintMotorData' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IPhysicsPrismaticConstraintMotorData? MotorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearLimit: 'Float32' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 1.0 in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float LinearLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLimits: 'Boolean' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: false in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool HasLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
