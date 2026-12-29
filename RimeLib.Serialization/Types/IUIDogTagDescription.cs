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
	/// UIDogTagDescription, declared in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// Default of UIItemDescription.IgnoreBuild: true in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIDogTagDescription :
		IUIItemDescription
	{
		/// <remarks>
		/// IgnoreBuild: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		new bool IgnoreBuild
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
