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
	/// SoundLocatorStrategy_BarrelLocator, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ISoundLocatorStrategy_BarrelLocator :
		ISoundLocatorStrategy
	{
		/// <remarks>
		/// Locators: 'BarrelLocator[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IBarrelLocator> Locators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
