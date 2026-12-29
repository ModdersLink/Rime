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
	/// CursorConfinementRect, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface ICursorConfinementRect
	{
		/// <remarks>
		/// Min: 'ScreenPosition' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { X: 0, Y: 0 } in Casablanca, Kingston.<br/>
		/// </remarks>
		IScreenPosition Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'ScreenPosition' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { X: 0, Y: 0 } in Casablanca, Kingston.<br/>
		/// </remarks>
		IScreenPosition Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
