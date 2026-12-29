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
	/// BoolProvider_HasStatusEffectCondition, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBoolProvider_HasStatusEffectCondition :
		IBoolProvider
	{
		/// <remarks>
		/// Who: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectRef: 'BWStatusEffectReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { StatusEffect: null } in Beyond.<br/>
		/// </remarks>
		IBWStatusEffectReference StatusEffectRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
