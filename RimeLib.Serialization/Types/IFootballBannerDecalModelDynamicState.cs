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
	/// FootballBannerDecalModelDynamicState, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballBannerDecalModelDynamicState
	{
		/// <remarks>
		/// CommonState: 'BannerDecalCommonStateData' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Animation: { OriginPoint: { Position: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Scale: 1.0, PointType: 0 }, DestinationPoint: { Position: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Scale: 1.0, PointType: 0 }, TiltTimeCurve: 0, PositionTimeCurve: 0, TiltDuration: 0.0, ScaleTimeCurve: 0, PositionDuration: 0.0, ScaleDuration: 0.0 }, ScreenSafeZone: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, OffsetBias: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Offset: { x: 0.0, y: 0.0, z: 0.0 }, Orientation: { x: 0.0, y: 0.0, z: 0.0 }, PositionLimit: { x: 0.0, y: 0.0, z: 0.0 }, Position: { x: 0.0, y: 0.0, z: 0.0 }, ScreenPosition: { x: 0.0, y: 0.0, z: 0.0 }, ScreenPivotZone: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, ScreenSafeScale: { x: 0.0, y: 0.0 }, ImageSize: { x: 0.0, y: 0.0 }, Placement: 0, ScaleOffsetAnchor: 0, PivotDuration: 0.0, IsEnabled: false, IsEnlarged: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IBannerDecalCommonStateData CommonState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BannerState: 'BannerDecalModelStateData' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { TexCoord: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, TiltAngle: { x: 0.0, y: 0.0, z: 0.0 }, MutAdditiveColor: { x: 0.0, y: 0.0, z: 0.0 }, MutSubtractiveColor: { x: 0.0, y: 0.0, z: 0.0 }, MutProgramColor: { x: 0.0, y: 0.0, z: 0.0 }, Scale: 0.0, MeshGroupID: 0, MutBorderIntensity: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IBannerDecalModelStateData BannerState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
