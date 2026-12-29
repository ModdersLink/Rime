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
	/// MovementBehaviorFreeze, declared in Contact, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2.<br/>
	/// Default of MovementBehavior.Name: "Freeze" in PVZGW2.<br/>
	/// </remarks>
	public interface IMovementBehaviorFreeze :
		IMEMovementBehavior,
		IPVZMovementBehavior
	{
		/// <remarks>
		/// AllowRotation: 'Boolean' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: false in Contact, PVZGW2.<br/>
		/// </remarks>
		bool AllowRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
