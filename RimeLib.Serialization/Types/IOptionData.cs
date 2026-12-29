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
	/// OptionData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IOptionData :
		IIOptionData
	{
		/// <summary>
		/// The type of OptionData.AvailabilityExpression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceExpressionGraphBase?: 'DiceExpressionGraphBase' from Glacier.<br/>
		/// IDiceExpression?: 'DiceExpression' from Kingston.<br/>
		/// </remarks>
		public union AvailabilityExpressionUnion(IDiceExpressionGraphBase?, IDiceExpression?);

		/// <summary>
		/// The type of OptionData.OnChangedExpression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceExpressionGraphBase?: 'DiceExpressionGraphBase' from Glacier.<br/>
		/// IDiceExpression?: 'DiceExpression' from Kingston.<br/>
		/// </remarks>
		public union OnChangedExpressionUnion(IDiceExpressionGraphBase?, IDiceExpression?);

		/// <remarks>
		/// AvailabilityExpression: 'DiceExpressionGraphBase' in Glacier, 'DiceExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		AvailabilityExpressionUnion AvailabilityExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnChangedExpression: 'DiceExpressionGraphBase' in Glacier, 'DiceExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OnChangedExpressionUnion OnChangedExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileOptionData: 'ProfileOptionData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IProfileOptionData? ProfileOptionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantApply: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool InstantApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
