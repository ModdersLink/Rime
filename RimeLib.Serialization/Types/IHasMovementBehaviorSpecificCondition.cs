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
	/// HasMovementBehaviorSpecificCondition, declared in Contact, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHasMovementBehaviorSpecificCondition :
		IAIBehaviorTreeBoolProvider
	{
		/// <remarks>
		/// MovementBehavior: 'MovementBehavior' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMovementBehavior? MovementBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
