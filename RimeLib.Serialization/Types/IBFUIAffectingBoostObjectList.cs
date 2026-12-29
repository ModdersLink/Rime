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
	/// BFUIAffectingBoostObjectList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIAffectingBoostObjectList :
		IUIObjectList
	{
		/// <remarks>
		/// Boosts: 'BFUIAffectingBoostObject[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIAffectingBoostObject?> Boosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
