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
	/// HudVehicleTrackerData, declared in DAI, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, MOHW, Venice.<br/>
	/// </remarks>
	public interface IHudVehicleTrackerData :
		IUIPartData
	{
		/// <remarks>
		/// EdgePointer: 'EdgePointerData' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable in DAI, none in MOHW, Venice.<br/>
		/// Default: { NegativeXLimit: -0.5, PositiveXLimit: 0.5, NegativeYLimit: -0.5, PositiveYLimit: 0.5 } in DAI, Venice.<br/>
		/// </remarks>
		IEdgePointerData EdgePointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadarSensitivity: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float RadarSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatSensitivity: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float HeatSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 88 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon FriendlyTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 87 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon EnemyTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutsideScreenTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 27 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon OutsideScreenTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissileTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 87 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon MissileTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissileLockTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 85 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon MissileLockTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaserPaintedVehicleTrackerIcon: 'UIHudIcon' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 86 in DAI, Venice.<br/>
		/// </remarks>
		UIHudIcon LaserPaintedVehicleTrackerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 120000.0 in DAI, Venice.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconSize: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 20.0 in DAI, Venice.<br/>
		/// </remarks>
		float IconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceIconShrinkFactor: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float DistanceIconShrinkFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTargetData: 'VehicleTrackerRenderTargetData' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable in DAI, none in MOHW, Venice.<br/>
		/// Default: { RenderTargetIndex: 0, RenderTargetApectRatio: 1.55, ScaleSize: 1.0, PositionOffset: { x: 0.0, y: 0.0 }, UseRenderTarget: false } in DAI, { PositionOffset: { x: 0.0, y: 0.0 }, RenderTargetIndex: 0, RenderTargetApectRatio: 1.55, ScaleSize: 1.0, UseRenderTarget: false } in Venice.<br/>
		/// </remarks>
		IVehicleTrackerRenderTargetData RenderTargetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableEdgePointers: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool EnableEdgePointers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowTracker: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: true in DAI, Venice.<br/>
		/// </remarks>
		bool ShowTracker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTrackerSignatures: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool UseTrackerSignatures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackLaserPaintedObjects: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool TrackLaserPaintedObjects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackOnlyUsedVehicles: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: true in DAI, Venice.<br/>
		/// </remarks>
		bool TrackOnlyUsedVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraComponentTransform: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool UseCameraComponentTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
