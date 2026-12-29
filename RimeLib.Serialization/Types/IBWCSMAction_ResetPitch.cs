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
	/// BWCSMAction_ResetPitch, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ResetPitch :
		IBWCSMAction
	{
		/// <remarks>
		/// EasingResetPitchCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? EasingResetPitchCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToResetPitchCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? TimeToResetPitchCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
