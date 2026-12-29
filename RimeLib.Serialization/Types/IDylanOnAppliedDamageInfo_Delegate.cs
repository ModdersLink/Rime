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
	/// DylanOnAppliedDamageInfo_Delegate, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanOnAppliedDamageInfo_Delegate :
		IDylanOnAppliedDamageInfo
	{
		/// <remarks>
		/// GameEffectDamageData: 'ElementalDamageData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 } in Morrison.<br/>
		/// </remarks>
		IElementalDamageData GameEffectDamageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Morrison.<br/>
		/// </remarks>
		IStatFloat Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameEffect: 'GameEffectBlueprintReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { GameEffectBlueprint: null } in Morrison.<br/>
		/// </remarks>
		IGameEffectBlueprintReference GameEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDamageAppliedFunction: 'OnDamageAppliedDelegate' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		OnDamageAppliedDelegate OnDamageAppliedFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDamageAppliedDelegateValidated: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OnDamageAppliedDelegateValidated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
