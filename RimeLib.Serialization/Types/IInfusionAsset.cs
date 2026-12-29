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
	/// InfusionAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IInfusionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FunctionInfo: 'InfusionFunctionInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ElementalDamage: { ResistanceNegation: { Provider: null, Formula: null, DefaultValue: 0.0 }, Damage: { Provider: null, Formula: null, DefaultValue: 1.0 }, DamageType: 0 }, EventInfo: { Tags: { Tags: null }, GameEffectTags: { Tags: null }, MaxStacks: 0, EventCountTimeout: 0.0, EventMatchType: 0, EventCount: 0, TriggerChance: 0.0, EventType: 0, IsOnlyTriggeredByOwner: false }, PassiveFunction: null, ProcFunction: null, ModifierValue: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 }, LifetimeValue: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 }, Cooldown: 0.0, Modifier: 0.0, Lifetime: 0.0 } in Morrison.<br/>
		/// </remarks>
		IInfusionFunctionInfo FunctionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatInfo: 'InfusionStatInfo' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StatValueValue: { MaxValue: 0.0, Value: 0.0, StepValue: 0.0, MinValue: 0.0, ValueType: 0 }, StatModifier: { Key: { Category: 0, StatHash: 0, CanAssetBeNull: true }, Value: 0.0 }, StatContext: 0 } in Morrison.<br/>
		/// </remarks>
		IInfusionStatInfo StatInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfusionTrigger: 'InfusionTrigger' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		InfusionTrigger InfusionTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference NotificationName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfusionName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference InfusionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfusionType: 'InfusionType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		InfusionType InfusionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfusionId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint InfusionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
