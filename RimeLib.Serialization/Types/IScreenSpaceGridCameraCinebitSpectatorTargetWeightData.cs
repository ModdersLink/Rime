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
	/// ScreenSpaceGridCameraCinebitSpectatorTargetWeightData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IScreenSpaceGridCameraCinebitSpectatorTargetWeightData :
		ICameraCinebitSpectatorTargetWeightData
	{
		/// <remarks>
		/// ScreenSpaceGrid: 'ScreenSpaceGridData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IScreenSpaceGridData? ScreenSpaceGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFinders: 'ScreenSpaceGridTargetFinderData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IScreenSpaceGridTargetFinderData?> TargetFinders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
