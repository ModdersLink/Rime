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
	/// TrackedAction_ProximityScore, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITrackedAction_ProximityScore :
		ITrackedAction
	{
		/// <remarks>
		/// ProximityModulationCurve: 'FloatCurve' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFloatCurve? ProximityModulationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedModulationCurve: 'FloatCurve' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFloatCurve? SpeedModulationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
