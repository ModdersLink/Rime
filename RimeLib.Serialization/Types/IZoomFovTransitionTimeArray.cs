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
	/// ZoomFovTransitionTimeArray, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IZoomFovTransitionTimeArray :
		IAsset
	{
		/// <remarks>
		/// ZoomLevelFovTransitionTimes: 'ZoomLevelFovTransitionTime[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IZoomLevelFovTransitionTime?> ZoomLevelFovTransitionTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
