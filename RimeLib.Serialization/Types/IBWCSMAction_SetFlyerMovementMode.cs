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
	/// BWCSMAction_SetFlyerMovementMode, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 1 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetFlyerMovementMode :
		IBWCSMAction
	{
		/// <remarks>
		/// MovementMode: 'AIFlyerMovementMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		AIFlyerMovementMode MovementMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
