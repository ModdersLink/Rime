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
	/// PVZBehaviorImpDetonate, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of PVZBehavior.BehaviorIdentifier: -1610896734 in PVZGW2.<br/>
	/// Default of PVZBehavior.Name: "Imp Detonate" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZBehaviorImpDetonate :
		IPVZBehavior
	{
		/// <remarks>
		/// PostTauntDelay: 'FloatProvider' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? PostTauntDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
