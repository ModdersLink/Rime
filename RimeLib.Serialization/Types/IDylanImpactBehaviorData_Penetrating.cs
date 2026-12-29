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
	/// DylanImpactBehaviorData_Penetrating, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWProjectileImpactBehaviorDataBase.TriggerDetonationOnImpact: false in Morrison.<br/>
	/// </remarks>
	public interface IDylanImpactBehaviorData_Penetrating :
		IBWProjectileImpactBehaviorDataBase
	{
		/// <remarks>
		/// TriggerDetonationOnStop: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool TriggerDetonationOnStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
