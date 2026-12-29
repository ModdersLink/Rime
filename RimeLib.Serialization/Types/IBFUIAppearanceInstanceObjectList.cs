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
	/// BFUIAppearanceInstanceObjectList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIAppearanceInstanceObjectList :
		IUIObjectList
	{
		/// <remarks>
		/// Appearances: 'BFUIAppearanceInstanceObject[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIAppearanceInstanceObject?> Appearances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
