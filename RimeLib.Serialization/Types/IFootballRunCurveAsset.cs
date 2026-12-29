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
	/// FootballRunCurveAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballRunCurveAsset :
		IBaseRunCurveAsset
	{
		/// <remarks>
		/// SpeedCurves: 'PiecewiseLinearCurve[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPiecewiseLinearCurve> SpeedCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscCurves: 'PiecewiseLinearCurve[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPiecewiseLinearCurve> MiscCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedShapes: 'LinearShape[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<ILinearShape> SpeedShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowUrgSpeedShape: 'LinearShape' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { YUp_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YUp_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XUp_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XUp_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XDownMirrored_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XDownMirrored_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YDown_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YDown_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XDown_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XDown_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, MinYCruise: 0.0, MaxYCruise: 0.0, Len: 0, DownLen: 0 } in Madden25.<br/>
		/// </remarks>
		ILinearShape LowUrgSpeedShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcTurnDist: 'PrecalculatedTurnDist' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { MoveAngleInc: 0.0, SpeedInc: 0.0, MoveAngleIncInv: 0.0, SpeedIncInv: 0.0, MaxMoveAngleIdx: 0.0, MaxSpeedIdx: 0.0, MaxSpeed: 0.0, NumMoveAngles: 0, NumSpeeds: 0, MinTurnDist: null } in Madden25.<br/>
		/// </remarks>
		IPrecalculatedTurnDist PrecalcTurnDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunCurveData: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? RunCurveData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePercentageSpeedCurve: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool UsePercentageSpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
