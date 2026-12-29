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
	/// UIMinimapZoomConfig, declared in DAI, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in DAI, ValueType in Venice.<br/>
	/// </remarks>
	public interface IUIMinimapZoomConfig
	{
		/// <remarks>
		/// Data: 'MinimapData' in DAI, Venice.<br/>
		/// Flags: Blittable in DAI, none in Venice.<br/>
		/// Default: { OverlayColor: { x: 1.0, y: 1.0, z: 1.0 }, CameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, Position: { x: 1145.0, y: 135.0 }, AnchorPosHorizontal: 0.0, AnchorPosVertical: 0.0, Size: { x: 210.0, y: 210.0 }, CameraFov: 25.0, CameraDistance: 150.0, CameraLookDistance: 150.0, OverlayAlpha: 1.0, CameraRotation: 0.0, InnerZoomFactor: 2, MaxZoomLevels: 1, StartZoomLevel: 1, RotationFromPlayer: true, PositionFromPlayer: true, CenterOnCombatArea: false } in DAI, { Position: { x: 1145.0, y: 135.0 }, CameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, Size: { x: 210.0, y: 210.0 }, OverlayColor: { x: 1.0, y: 1.0, z: 1.0 }, AnchorPosVertical: 0.0, AnchorPosHorizontal: 0.0, CameraLookDistance: 150.0, CameraDistance: 150.0, CameraFov: 25.0, OverlayAlpha: 1.0, CameraRotation: 0.0, StartZoomLevel: 1, InnerZoomFactor: 2, MaxZoomLevels: 1, CenterOnCombatArea: false, RotationFromPlayer: true, PositionFromPlayer: true } in Venice.<br/>
		/// </remarks>
		IMinimapData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'UIMinimapZoomState' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in Venice.<br/>
		/// Default: 0 in DAI, Venice.<br/>
		/// </remarks>
		UIMinimapZoomState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
