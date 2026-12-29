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
	/// AIStateCondition, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAIStateCondition :
		IActionCondition
	{
		/// <remarks>
		/// AIState: 'ConditionAIStates' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ConditionAIStates AIState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictSearchAreaToSecondarySearch: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool RestrictSearchAreaToSecondarySearch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
