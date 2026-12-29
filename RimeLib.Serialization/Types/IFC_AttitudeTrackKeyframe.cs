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
	/// FC_AttitudeTrackKeyframe, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_AttitudeTrackKeyframe :
		IFC_GameStateTrackKeyframe
	{
		/// <remarks>
		/// Attitude: 'FC_AttitudeGameStateMapping' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_AttitudeGameStateMapping? Attitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
