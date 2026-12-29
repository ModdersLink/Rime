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
	/// ATIntentVectorAction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IATIntentVectorAction :
		IATActionNode
	{
		/// <remarks>
		/// Intent: 'InputTreeIntentVector' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		InputTreeIntentVector Intent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'ATVectorInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATVectorInput? Value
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
