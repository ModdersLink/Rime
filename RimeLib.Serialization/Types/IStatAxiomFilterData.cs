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
	/// StatAxiomFilterData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStatAxiomFilterData
	{
		/// <remarks>
		/// LeftParameter: 'StatAxiomParameterData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { ParameterType: -1, ParameterIndex: -1, KeyIndex: -1, ImmediateValue: { ValueType: 0, IntegerValue: 0, FloatValue: 0.0, CategoryValue: null, BoolValue: false } } in Casablanca, { TweakableValue: { TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: -1 }, ImmediateValue: { CategorizationValue: null, CategoryValue: null, ValueType: 0, CategorizationIndex: -1, IntegerValue: 0, FloatValue: 0.0, BoolValue: false }, ParameterType: -1, ParameterIndex: -1, KeyIndex: -1 } in Glacier, { TweakableValue: { TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, ValueType: -1 }, ImmediateValue: { CategoryValue: null, FloatValue: 0.0, ValueType: 0, IntegerValue: 0, BoolValue: false }, ParameterType: -1, ParameterIndex: -1, KeyIndex: -1 } in Kingston.<br/>
		/// </remarks>
		IStatAxiomParameterData LeftParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Operation: 'StatAxiomFilterOperationType' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		StatAxiomFilterOperationType Operation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightParameter: 'StatAxiomParameterData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { ParameterType: -1, ParameterIndex: -1, KeyIndex: -1, ImmediateValue: { ValueType: 0, IntegerValue: 0, FloatValue: 0.0, CategoryValue: null, BoolValue: false } } in Casablanca, { TweakableValue: { TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: -1 }, ImmediateValue: { CategorizationValue: null, CategoryValue: null, ValueType: 0, CategorizationIndex: -1, IntegerValue: 0, FloatValue: 0.0, BoolValue: false }, ParameterType: -1, ParameterIndex: -1, KeyIndex: -1 } in Glacier, { TweakableValue: { TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, ValueType: -1 }, ImmediateValue: { CategoryValue: null, FloatValue: 0.0, ValueType: 0, IntegerValue: 0, BoolValue: false }, ParameterType: -1, ParameterIndex: -1, KeyIndex: -1 } in Kingston.<br/>
		/// </remarks>
		IStatAxiomParameterData RightParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
