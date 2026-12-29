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
	/// PhysicsCollisionOptions, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Morrison, ValueType in Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPhysicsCollisionOptions
	{
		/// <remarks>
		/// QueryPreset: 'PhysicsQueryPreset' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: -1980983591 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		PhysicsQueryPreset QueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitCategories: 'PhysicsCollisionCategory[]' in Roboto, Talladega.<br/>
		/// Flags: none in Roboto, Talladega.<br/>
		/// </remarks>
		IList<PhysicsCollisionCategory> HitCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
