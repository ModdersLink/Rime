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
	/// UIPingMarkerConfiguration, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IUIPingMarkerConfiguration :
		IAsset
	{
		/// <remarks>
		/// BaseScale: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.4 in Casablanca.<br/>
		/// </remarks>
		float BaseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Padding: 'PingMarkerPadding' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { ContextIconPadding: { x: 0.0, y: 0.0 }, MarkerIconPadding: { x: 0.0, y: 0.0 }, PlacementDotPadding: { x: 0.0, y: 0.0 }, PlacementAnimPadding: { x: 0.0, y: 0.0 }, LocationNamePadding: { x: 0.0, y: 0.0 }, DistancePadding: { x: 0.0, y: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		IPingMarkerPadding Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextIconSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 64.0, y: 64.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 ContextIconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerIconSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 64.0, y: 96.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 MarkerIconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementDotSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 16.0, y: 16.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 PlacementDotSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementAnimSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 30.0, y: 15.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 PlacementAnimSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerTextSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 256.0, y: 24.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 MarkerTextSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementDotSpacing: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -5.0 in Casablanca.<br/>
		/// </remarks>
		float PlacementDotSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementAnimSpacing: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -5.0 in Casablanca.<br/>
		/// </remarks>
		float PlacementAnimSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextIconSpacing: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 64.0 in Casablanca.<br/>
		/// </remarks>
		float ContextIconSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerTextSpacing: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 15.0 in Casablanca.<br/>
		/// </remarks>
		float MarkerTextSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinProjectedLookAtRadius: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 85.0 in Casablanca.<br/>
		/// </remarks>
		float MinProjectedLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionPingMarkerAlpha: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.25 in Casablanca.<br/>
		/// </remarks>
		float OcclusionPingMarkerAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationNameFont: 'UIElementFontStyle' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUIElementFontStyle? LocationNameFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFont: 'UIElementFontStyle' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUIElementFontStyle? DistanceFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSettings: 'UIPingMarkerAnimationSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { IconOpacityCurve: null, IconVerticalOffsetCurve: null, PlacementDotOpacityCurve: null, PlacementAnimOpacityCurve: null, PlacementAnimScaleCurve: null, TextOpacityCurve: null, TextLocalVerticalOffsetCurve: null, Duration: 0.5, PlacementAnimDuration: 0.7 } in Casablanca.<br/>
		/// </remarks>
		IUIPingMarkerAnimationSettings AnimationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfBehavior: 'UIPingMarkerBehavior' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { CloseDistance: 30.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, LookAtHalfAngle: 15.0, MinLookAtOpacityScale: 0.5, MaxLookAtOpacityScale: 1.0, MinLookAtOpacityScaleADS: 0.1, MaxLookAtOpacityScaleADS: 0.75, IconFadeAwayBeginOpacity: 0.4, IconFadeAwayEndOpacity: 0.0, MagneticToScreen: false, ContextIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, MarkerIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, PlacementDotVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, PlacementAnimVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, LocationNameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, PickupNameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca.<br/>
		/// </remarks>
		IUIPingMarkerBehavior SelfBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
