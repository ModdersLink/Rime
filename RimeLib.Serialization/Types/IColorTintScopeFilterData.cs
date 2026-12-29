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
	/// ColorTintScopeFilterData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IColorTintScopeFilterData :
		IScopeFilterData
	{
		/// <remarks>
		/// ColorTintData: 'ColorTintData' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Contrast: { x: 1.0, y: 1.0, z: 1.0 }, Brightness: { x: 1.0, y: 1.0, z: 1.0 }, Saturation: { x: 1.0, y: 1.0, z: 1.0 }, Hue: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IColorTintData ColorTintData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
