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
	/// BT_DoNavigateProperties, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoNavigateProperties :
		IBTTaskFunc
	{
		/// <remarks>
		/// Properties: 'NavProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { NavigationAvoidRange: 30.0, OffTrailResetTime: 0.2, NavigationRange: 40.0, RacingLine: false, MultipleLane: false, Avoidance: true, Prediction: false, ObeyIntersection: false, TargetTrailCenter: false, MovementStuckReset: true, OffTrailReset: false, RacingCurvature: false, Cookies: true } in NFS12.<br/>
		/// </remarks>
		INavProperties Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
