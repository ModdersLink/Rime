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
	/// MECSMAction_ApplyDamageModifier, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ApplyDamageModifier :
		IMECSMAction_TargetedBase
	{
		/// <remarks>
		/// DamageType: 'MEDamageType' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEDamageType? DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageModifier: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? DamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
