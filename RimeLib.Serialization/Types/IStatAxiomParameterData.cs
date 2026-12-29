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
	/// StatAxiomParameterData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStatAxiomParameterData
	{
		/// <remarks>
		/// ParameterType: 'StatParameterType' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		StatParameterType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterIndex: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int ParameterIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyIndex: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int KeyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmediateValue: 'StatDataValue' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { ValueType: 0, IntegerValue: 0, FloatValue: 0.0, CategoryValue: null, BoolValue: false } in Casablanca, { CategorizationValue: null, CategoryValue: null, ValueType: 0, CategorizationIndex: -1, IntegerValue: 0, FloatValue: 0.0, BoolValue: false } in Glacier, { CategoryValue: null, FloatValue: 0.0, ValueType: 0, IntegerValue: 0, BoolValue: false } in Kingston.<br/>
		/// </remarks>
		IStatDataValue ImmediateValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TweakableValue: 'TweakableDataValue' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, ValueType: -1 } in Glacier, { TweakableFloat: { SettingReference: { Item: null }, FallbackValue: 0.0 }, TweakableBool: { SettingReference: { Item: null }, FallbackValue: false }, TweakableInt: { SettingReference: { Item: null }, FallbackValue: 0 }, ValueType: -1 } in Kingston.<br/>
		/// </remarks>
		ITweakableDataValue TweakableValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
