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
	/// PowerCondition, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IPowerCondition
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailString: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference FailString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
