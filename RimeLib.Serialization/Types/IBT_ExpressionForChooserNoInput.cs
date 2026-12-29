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
	/// BT_ExpressionForChooserNoInput, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBT_ExpressionForChooserNoInput :
		IBTChooseFunc
	{
		/// <summary>
		/// The type of BT_ExpressionForChooserNoInput.ChoiceFunction, which differs between games.
		/// </summary>
		/// <remarks>
		/// BTNOInputChooserDelegate: 'BTNOInputChooserDelegate' from FC25, FC26, Madden25, Madden26.<br/>
		/// _type_0xd67c846e: '_type_0xd67c846e' from Glacier.<br/>
		/// _type_0xf7eb2926: '_type_0xf7eb2926' from Kingston.<br/>
		/// </remarks>
		public union ChoiceFunctionUnion(BTNOInputChooserDelegate, _type_0xd67c846e, _type_0xf7eb2926);

		/// <remarks>
		/// ChoiceFunction: 'BTNOInputChooserDelegate' in FC25, FC26, Madden25, Madden26, '_type_0xd67c846e' in Glacier, '_type_0xf7eb2926' in Kingston.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		ChoiceFunctionUnion ChoiceFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
