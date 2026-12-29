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
	/// IntegerProvider_GetStatusEffectStackCount, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact.<br/>
	/// </remarks>
	public interface IIntegerProvider_GetStatusEffectStackCount :
		IIntegerProvider,
		IMEIntegerProvider
	{
		/// <summary>
		/// The type of IntegerProvider_GetStatusEffectStackCount.StatusEffectRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWStatusEffectReference: 'BWStatusEffectReference' from Beyond.<br/>
		/// IMEStatusEffectReference: 'MEStatusEffectReference' from Contact.<br/>
		/// </remarks>
		public union StatusEffectRefUnion(IBWStatusEffectReference, IMEStatusEffectReference);

		/// <remarks>
		/// Who: 'EntityProvider' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectRef: 'BWStatusEffectReference' in Beyond, 'MEStatusEffectReference' in Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// Default: { StatusEffect: null } in Beyond, Contact.<br/>
		/// </remarks>
		StatusEffectRefUnion StatusEffectRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
