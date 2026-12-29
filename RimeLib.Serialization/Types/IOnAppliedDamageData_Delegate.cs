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
	/// OnAppliedDamageData_Delegate, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IOnAppliedDamageData_Delegate :
		IOnAppliedDamageData
	{
		/// <remarks>
		/// GameEffectDamageData: 'ElementalDamageData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 } in Beyond.<br/>
		/// </remarks>
		IElementalDamageData GameEffectDamageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnAppliedDamageDelegate: 'OnAppliedDamageDelegate' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		OnAppliedDamageDelegate OnAppliedDamageDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameEffect: 'GameEffectBlueprintReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { GameEffectBlueprint: null } in Beyond.<br/>
		/// </remarks>
		IGameEffectBlueprintReference GameEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnAppliedDamageDelegateValidated: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool OnAppliedDamageDelegateValidated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
