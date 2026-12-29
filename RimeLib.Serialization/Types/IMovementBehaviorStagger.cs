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
	/// MovementBehaviorStagger, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of MovementBehavior.Name: "Stagger" in PVZGW2.<br/>
	/// </remarks>
	public interface IMovementBehaviorStagger :
		IPVZMovementBehavior
	{
		/// <remarks>
		/// StopAtGoal: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		bool StopAtGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
