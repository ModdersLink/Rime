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
	/// MECSMAction_RemoveStatusEffect, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_RemoveStatusEffect :
		IMECSMAction_TargetedBase
	{
		/// <remarks>
		/// StatusEffectRef: 'MEStatusEffectReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatusEffect: null } in Contact.<br/>
		/// </remarks>
		IMEStatusEffectReference StatusEffectRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveOnEnd: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool RemoveOnEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAllStatusEffectOfSameType: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool RemoveAllStatusEffectOfSameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
