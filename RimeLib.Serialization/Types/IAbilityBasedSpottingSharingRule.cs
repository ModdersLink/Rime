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
	/// AbilityBasedSpottingSharingRule, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityBasedSpottingSharingRule :
		ISpottingSharingRule
	{
		/// <remarks>
		/// AbilityCategoryTags: 'CategorizationTagCollection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ICategorizationTagCollection? AbilityCategoryTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
