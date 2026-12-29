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
	/// BFUICustomLayout, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFUICustomLayout
	{
		/// <remarks>
		/// SnapSettings: 'BFUISnapLayoutSettings' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Left: 0, Right: 0, Top: 0, Bottom: 0 } in Casablanca, Tunguska, { Bottom: 0, Left: 0, Right: 0, Top: 0 } in Kingston.<br/>
		/// </remarks>
		IBFUISnapLayoutSettings SnapSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDefaultLayout: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool OverrideDefaultLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
