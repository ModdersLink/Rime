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
	/// MaterialPropertyHazardData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMaterialPropertyHazardData :
		IPhysicsMaterialRelationPropertyData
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
	}
}
