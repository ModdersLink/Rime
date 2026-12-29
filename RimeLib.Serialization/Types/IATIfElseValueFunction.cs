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
	/// ATIfElseValueFunction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IATIfElseValueFunction :
		IATFunctionNode
	{
		/// <remarks>
		/// Condition: 'ATConditionInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATConditionInput? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputWhenTrue: 'ATFloatInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATFloatInput? InputWhenTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputWhenFalse: 'ATFloatInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATFloatInput? InputWhenFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
