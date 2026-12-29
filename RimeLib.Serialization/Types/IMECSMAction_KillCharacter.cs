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
	/// MECSMAction_KillCharacter, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_KillCharacter :
		IBWCSMAction
	{
		/// <remarks>
		/// DisablePhysicsProvider: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? DisablePhysicsProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayToDisablePhysics: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? DelayToDisablePhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisablePhysics: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool DisablePhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
