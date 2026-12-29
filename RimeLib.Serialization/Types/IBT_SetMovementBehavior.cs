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
	/// BT_SetMovementBehavior, declared in Contact, DAI, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_SetMovementBehavior :
		IBTTaskFunc
	{
		/// <remarks>
		/// Behavior: 'MovementBehavior' in Contact, DAI, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, DAI, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMovementBehavior? Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'TacticsTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		TacticsTarget Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
