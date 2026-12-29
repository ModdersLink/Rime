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
	/// GameEffectModifierEffect, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IGameEffectModifierEffect :
		ICreatureModifierEffect
	{
		/// <remarks>
		/// DamageInfo: 'GameEffectModifierDamageInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ElementalDamage: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 }, DescriptionFlag: 0, ResistanceNegation: 0.0, ReactionDescriptionFlags: 0, Penetration: 0.0, ForceOfImpact: 0.0, ReactionElement: 0 } in Morrison.<br/>
		/// </remarks>
		IGameEffectModifierDamageInfo DamageInfo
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
		/// Modifier: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
