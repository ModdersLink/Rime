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
	/// ATIntentAction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IATIntentAction :
		IATActionNode
	{
		/// <remarks>
		/// Entity: 'ATEntityInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATEntityInput? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		InputTreeIntent Intent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'ATFloatInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATFloatInput? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// When: 'ATConditionInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATConditionInput? When
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
