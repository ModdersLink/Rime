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
	/// AimAssistState, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAimAssistState
	{
		/// <remarks>
		/// AimingEnvironmentTarget: 'AimingEnvironmentTarget' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false } in Glacier.<br/>
		/// </remarks>
		IAimingEnvironmentTarget AimingEnvironmentTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingEnvironmentProposedTarget: 'AimingEnvironmentTarget' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false } in Glacier.<br/>
		/// </remarks>
		IAimingEnvironmentTarget AimingEnvironmentProposedTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 AimAssistOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReticleSpeed: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 ReticleSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistTargetFilteringOverrideData: 'AimAssistTargetFilteringCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAimAssistTargetFilteringCollectionData? AimAssistTargetFilteringOverrideData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistData: 'SoldierAimAssistData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISoldierAimAssistData? AimAssistData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifficultyData: 'DifficultyData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDifficultyData? DifficultyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractDistanceFallOff: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 AttractDistanceFallOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementInput: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 MovementInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickyProfileOptionsModifier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float StickyProfileOptionsModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomTimer: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SnapZoomTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractZoomingPostTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AttractZoomingPostTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractZoomingPostTimer: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AttractZoomingPostTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomTransitionFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float ZoomTransitionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomProfileOptionsModifier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float SnapZoomProfileOptionsModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookSpeedUniformAimingDivergenceScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float LookSpeedUniformAimingDivergenceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomBreakAwayTimer: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SnapZoomBreakAwayTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowdownProfileOptionsModifier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float SlowdownProfileOptionsModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SnapZoomTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8b88b9f9: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int _field_0x8b88b9f9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingRange: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AimingRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSnapZoomed: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsSnapZoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInAimingHelpActive: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ZoomInAimingHelpActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomHasChanged: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ZoomHasChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomAllowed: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool SnapZoomAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevel: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ZoomLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
