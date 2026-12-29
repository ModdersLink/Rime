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
	/// PhysicsSourcePartProperties, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IPhysicsSourcePartProperties
	{
		/// <remarks>
		/// AdditionalCategories: 'PhysicsCategorySet' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Categories: 0 } in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		IPhysicsCategorySet AdditionalCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
