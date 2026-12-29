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
	/// PlayerAbilitySetComponentData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilitySetComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// EntryInputActionMap: 'PlayerAbilityEntryInputContainer[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityEntryInputContainer> EntryInputActionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'PlayerAbilitySetCategoryModifier[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilitySetCategoryModifier> Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputQueueSize: 'Int32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		int InputQueueSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputQueueTimeout: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float InputQueueTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilitySetData: 'AbilitySetDynamicModifierData' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Default: { RechargeModifiers: null } in Casablanca, Walrus, { ProjectileSpeedMutators: null, InfiniteMagsMutators: null, RechargeModifiers: null, _field_0xee03b7fc: null } in Glacier, { _field_0x38966db7: null, InfiniteMagsMutators: null, ProjectileSpeedMutators: null, RechargeModifiers: null, _field_0x043803bd: null, ProjectileDragMutators: null } in Kingston.<br/>
		/// </remarks>
		IAbilitySetDynamicModifierData AbilitySetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetachPlayerOnDeath: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool DetachPlayerOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// switching: 'AbilitySwitchingAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAbilitySwitchingAsset? switching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAbilities: 'DefaultPlayerAbilityCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDefaultPlayerAbilityCollection? DefaultAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAbilitiesSupportedOnAnyEntry: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowAbilitiesSupportedOnAnyEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8ae1b22a: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x8ae1b22a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3ed5541b: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? _field_0x3ed5541b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleAbilitiesPreviousInput: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 899534898 in Kingston.<br/>
		/// </remarks>
		EntryInputAction CycleAbilitiesPreviousInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleAbilitiesNextInput: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 899534898 in Kingston.<br/>
		/// </remarks>
		EntryInputAction CycleAbilitiesNextInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
