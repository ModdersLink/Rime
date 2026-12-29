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
	/// FC_SpawnerEntitySourcePerformanceLoadedCondition, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_SpawnerEntitySourcePerformanceLoadedCondition :
		IFC_PerformanceLoadedCondition
	{
		/// <remarks>
		/// Actor: 'FC_ConvActor' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvActor? Actor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnRealm: 'Realm' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		Realm SpawnRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
