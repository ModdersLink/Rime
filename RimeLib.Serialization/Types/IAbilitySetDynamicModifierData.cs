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
	/// AbilitySetDynamicModifierData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAbilitySetDynamicModifierData
	{
		/// <remarks>
		/// RechargeModifiers: 'AbilityDynamicFloatModifier[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IAbilityDynamicFloatModifier> RechargeModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpeedMutators: 'AbilityDynamicTweakableFloatModifier[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAbilityDynamicTweakableFloatModifier> ProjectileSpeedMutators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteMagsMutators: 'AbilityDynamicPerTeamTweakableBoolModifier[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAbilityDynamicPerTeamTweakableBoolModifier> InfiniteMagsMutators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xee03b7fc: 'AbilityDynamicTweakableFloatModifier[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAbilityDynamicTweakableFloatModifier> _field_0xee03b7fc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x38966db7: 'AbilityDynamicTweakableFloatModifier[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAbilityDynamicTweakableFloatModifier> _field_0x38966db7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x043803bd: 'AbilityDynamicTweakableFloatModifier[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAbilityDynamicTweakableFloatModifier> _field_0x043803bd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileDragMutators: '_type_0x31a8021a[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<I_type_0x31a8021a> ProjectileDragMutators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
