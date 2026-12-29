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
	/// BeyondAimAssistMagnetismData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondAimAssistMagnetismData :
		IBeyondAimAssistData
	{
		/// <remarks>
		/// InputRatios: 'BeyondAimAssistAxisCurves' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { YawCurve: null, PitchCurve: null } in Beyond.<br/>
		/// </remarks>
		IBeyondAimAssistAxisCurves InputRatios
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRatios: 'BeyondAimAssistAxisCurves' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { YawCurve: null, PitchCurve: null } in Beyond.<br/>
		/// </remarks>
		IBeyondAimAssistAxisCurves TargetRatios
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
