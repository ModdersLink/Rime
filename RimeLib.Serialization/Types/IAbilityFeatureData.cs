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
	/// AbilityFeatureData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityFeatureData
	{
		/// <summary>
		/// The type of AbilityFeatureData.Feature, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceGameplayExpressionSingleFeature?: 'DiceGameplayExpressionSingleFeature' from Glacier.<br/>
		/// IDiceExpressionSingleFeature?: 'DiceExpressionSingleFeature' from Kingston.<br/>
		/// </remarks>
		public union FeatureUnion(IDiceGameplayExpressionSingleFeature?, IDiceExpressionSingleFeature?);

		/// <remarks>
		/// Feature: 'DiceGameplayExpressionSingleFeature' in Glacier, 'DiceExpressionSingleFeature' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		FeatureUnion Feature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityFeatureKickMask: 'UInt64' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ulong AbilityFeatureKickMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityFeatureResetMask: 'UInt64' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ulong AbilityFeatureResetMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
