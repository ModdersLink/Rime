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
	/// DiceUIViewModelExpressionEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIViewModelExpressionEntityData :
		IDiceUIExpressionEntityBaseData
	{
		/// <summary>
		/// The type of DiceUIViewModelExpressionEntityData.Expression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceUIViewModelExpressionGraph?: 'DiceUIViewModelExpressionGraph' from Glacier.<br/>
		/// IDiceUIViewModelExpression?: 'DiceUIViewModelExpression' from Kingston.<br/>
		/// </remarks>
		public union ExpressionUnion(IDiceUIViewModelExpressionGraph?, IDiceUIViewModelExpression?);

		/// <remarks>
		/// Expression: 'DiceUIViewModelExpressionGraph' in Glacier, 'DiceUIViewModelExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ExpressionUnion Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
