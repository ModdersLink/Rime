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
	/// DiceUIViewExpressionEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIViewExpressionEntityData :
		IDiceUIExpressionEntityBaseData
	{
		/// <summary>
		/// The type of DiceUIViewExpressionEntityData.Expression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceUIViewExpressionGraph?: 'DiceUIViewExpressionGraph' from Glacier.<br/>
		/// IDiceUIViewExpression?: 'DiceUIViewExpression' from Kingston.<br/>
		/// </remarks>
		public union ExpressionUnion(IDiceUIViewExpressionGraph?, IDiceUIViewExpression?);

		/// <remarks>
		/// Expression: 'DiceUIViewExpressionGraph' in Glacier, 'DiceUIViewExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ExpressionUnion Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
