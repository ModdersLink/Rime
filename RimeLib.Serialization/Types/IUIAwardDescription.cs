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
	/// UIAwardDescription, declared in Casablanca, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// Default of UIItemDescription.IgnoreBuild: true in DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIAwardDescription :
		IUIItemDescription
	{
		/// <remarks>
		/// IgnoreBuild: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		new bool IgnoreBuild
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
