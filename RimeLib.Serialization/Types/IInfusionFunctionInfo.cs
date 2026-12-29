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
	/// InfusionFunctionInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IInfusionFunctionInfo
	{
		/// <remarks>
		/// ElementalDamage: 'ElementalDamageData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 } in Morrison.<br/>
		/// </remarks>
		IElementalDamageData ElementalDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventInfo: 'InfusionEventFunctionInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, GameEffectTags: { Tags: null }, MaxStacks: 0, EventCountTimeout: 0.0, EventMatchType: 0, EventCount: 0, TriggerChance: 0.0, EventType: 0, IsOnlyTriggeredByOwner: false } in Morrison.<br/>
		/// </remarks>
		IInfusionEventFunctionInfo EventInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveFunction: 'ExpressionFunctionTypeInfoAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IExpressionFunctionTypeInfoAsset? PassiveFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcFunction: 'ExpressionFunctionTypeInfoAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IExpressionFunctionTypeInfoAsset? ProcFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierValue: 'GameConfigInfusionValue' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 } in Morrison.<br/>
		/// </remarks>
		IGameConfigInfusionValue ModifierValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LifetimeValue: 'GameConfigInfusionValue' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 } in Morrison.<br/>
		/// </remarks>
		IGameConfigInfusionValue LifetimeValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cooldown: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Cooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifier: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
