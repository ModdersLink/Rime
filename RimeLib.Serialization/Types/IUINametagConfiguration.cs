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
	/// UINametagConfiguration, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUINametagConfiguration :
		IAsset
	{
		/// <summary>
		/// The type of UINametagConfiguration.NameFont, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from Kingston.<br/>
		/// </remarks>
		public union NameFontUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of UINametagConfiguration.NameEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Casablanca, Tunguska.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from Kingston.<br/>
		/// </remarks>
		public union NameEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <summary>
		/// The type of UINametagConfiguration.DistanceFont, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from Kingston.<br/>
		/// </remarks>
		public union DistanceFontUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of UINametagConfiguration.DistanceEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Casablanca, Tunguska.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from Kingston.<br/>
		/// </remarks>
		public union DistanceEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <remarks>
		/// VerticalSoldierOffset: 'Float32' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float VerticalSoldierOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundOpacity: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.15 in Casablanca, Kingston.<br/>
		/// </remarks>
		float BackgroundOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float BackgroundScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextGradientOpacity: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.15 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TextGradientOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextGradientScale: 'Vec2' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 1.0, y: 1.0 } in Casablanca, { X: 1.0, Y: 1.0 } in Kingston.<br/>
		/// </remarks>
		IVec2 TextGradientScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorBaseScale: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float AnchorBaseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitIconBaseScale: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float KitIconBaseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmallIconScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.5 in Casablanca, Kingston.<br/>
		/// </remarks>
		float SmallIconScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameFont: 'UIElementFontStyle' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'RimeFontStyle' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		NameFontUnion NameFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameEffect: 'UIElementFontEffect' in Casablanca, Tunguska, 'RimeFontEffect' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		NameEffectUnion NameEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagAARampWidth: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float NameTagAARampWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagTextMargin: 'Vec2' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec2 NameTagTextMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagMinWidth: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float NameTagMinWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagFadeOutTime: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.1 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float NameTagFadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagMarks: 'UINametagMark[]' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IUINametagMark> NameTagMarks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFont: 'UIElementFontStyle' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'RimeFontStyle' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		DistanceFontUnion DistanceFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceEffect: 'UIElementFontEffect' in Casablanca, Tunguska, 'RimeFontEffect' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		DistanceEffectUnion DistanceEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularBarScale: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float CircularBarScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedBlinkRate: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SpottedBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedMinAlpha: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.3 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SpottedMinAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapIconMinHeightThreshold: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 4.0 in Casablanca, Kingston, Tunguska, 5.0 in Warsaw.<br/>
		/// </remarks>
		float MapIconMinHeightThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapIconMaxHeightThreshold: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 8.0 in Casablanca, Kingston, Tunguska, 10.0 in Warsaw.<br/>
		/// </remarks>
		float MapIconMaxHeightThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapIconMinScale: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 0.75 in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MapIconMinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapIconMinOpacity: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska, 0.65 in Warsaw.<br/>
		/// </remarks>
		float MapIconMinOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapIconMaxScale: 'Float32' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: 1.4 in Casablanca, Kingston, Tunguska, 1.2 in Warsaw.<br/>
		/// </remarks>
		float MapIconMaxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior SelfBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySquadBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior FriendlySquadBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySquadVehicleBehavior: 'UINametagBehavior' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca.<br/>
		/// </remarks>
		IUINametagBehavior FriendlySquadVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyBehavior: 'UINametagBehavior' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior FriendlyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySupplierBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior FriendlySupplierBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySquadLeaderBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior FriendlySquadLeaderBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior FriendlyVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyStationaryVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior FriendlyStationaryVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyGadgetBehavior: 'UINametagBehavior' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior FriendlyGadgetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyCrateBehavior: 'UISupplyCrateBehavior' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { CloseDistance: 30.0 } in Casablanca, Kingston.<br/>
		/// </remarks>
		IUISupplyCrateBehavior SupplyCrateBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralBehavior: 'UINametagBehavior' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior NeutralBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyBehavior: 'UINametagBehavior' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior EnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior EnemyVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyStationaryVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior EnemyStationaryVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyGadgetBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior EnemyGadgetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyBehavior: 'UINametagBehavior' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior SpottedEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior SpottedEnemyVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyStationaryVehicleBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior SpottedEnemyStationaryVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyGadgetBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior SpottedEnemyGadgetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirplaneSpottedEnemyBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior InAirplaneSpottedEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirplaneSpottedEnemyVehicleBehavior: 'UINametagBehavior' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca.<br/>
		/// </remarks>
		IUINametagBehavior InAirplaneSpottedEnemyVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirplaneSpottedStationaryVehicleBehavior: 'UINametagBehavior' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca.<br/>
		/// </remarks>
		IUINametagBehavior InAirplaneSpottedStationaryVehicleBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirplaneSpottedGadgetBehavior: 'UINametagBehavior' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca.<br/>
		/// </remarks>
		IUINametagBehavior InAirplaneSpottedGadgetBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillerSpottedEnemyBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior KillerSpottedEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnconfirmedSpottedEnemyBehavior: 'UINametagBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston.<br/>
		/// </remarks>
		IUINametagBehavior UnconfirmedSpottedEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorBehavior: 'UINametagBehavior' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Tunguska.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior SpectatorBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownBehavior: 'UINametagBehavior' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Tunguska.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior ManDownBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownTaggedBehavior: 'UINametagBehavior' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Tunguska.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, IconManDownAlpha: 1.0, LookAtObjectRadiusMultiplier: 1.0, MinObjectLookAtRadius: 25.0, HudElementLookAtRadius: 30.0, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, TextMinScale: 0.0, CurveScaleValues: null, MagneticToScreen: false, Occlude: true, OccludeHealth: false, OccludeName: false, EnableLookAtRadius: true, EnableSpottingLookAtTarget: true, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, ForegroundIconVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, AnimationVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } } in Casablanca, { CurveScaleValues: null, AnchorVerticalOffset: 2.0, CriticalDistance: 0.0, HudElementLookAtRadius: 30.0, IconManDownAlpha: 1.0, IconScalingStopDistance: 150.0, IconScalingStartDistance: 30.0, TextMinScale: 0.0, CloseDistance: 30.0, LookAtObjectRadiusMultiplier: 1.0, IconMinAlpha: 0.5, MinObjectLookAtRadius: 25.0, KitIconScale: 1.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinScale: 0.5, NameVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, AnimationVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, IconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, DistanceVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, HealthVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, ForegroundIconVisibility: { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } }, Occlude: true, OccludeHealth: false, DrawDirectionMarker: true, ScaleClippedIcon: false, OverrideDistanceScaling: false, MagneticToScreen: false, OccludeName: false, EnableLookAtRadius: true, Rotate: true, EnableSpottingLookAtTarget: true } in Kingston, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior ManDownTaggedBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveBlinkRate: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ActiveBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInTime: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FadeInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutTime: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PotentialTargetOpacity: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.5 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PotentialTargetOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthbarSize: 'Vec2' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec2 HealthbarSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthbarOpacity: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float HealthbarOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthbarBackgroundOpacity: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float HealthbarBackgroundOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ElementOffset: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 4.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ElementOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDown: 'UIManDown' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { BlinkRate: 0.2, PulseRate: 0.0, PulseAmplitude: 0.0, ActivePulseRate: 0.0, ActivePulseAmplitude: 0.0, ActiveKitIconScaleModifier: 1.0, SkippingRevivePulseRate: 0.0, SkippingRevivePulseAmplitude: 0.0, SkippingReviveKitIconScaleModifier: 0.65, SkippingReviveAlpha: 0.2, DrawOnMap: false, DrawOnMapForAllFriendly: false, UseManDownIconInMap: false } in Casablanca, { BlinkRate: 0.2, ActiveKitIconScaleModifier: 1.0, SkippingRevivePulseRate: 0.0, PulseRate: 0.0, ActivePulseRate: 0.0, SkippingReviveAlpha: 0.2, SkippingReviveKitIconScaleModifier: 0.65, PulseAmplitude: 0.0, ActivePulseAmplitude: 0.0, SkippingRevivePulseAmplitude: 0.0, DrawOnMap: false, DrawOnMapForAllFriendly: false, UseManDownIconInMap: false } in Kingston.<br/>
		/// </remarks>
		IUIManDown ManDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DimIconsAbove: 'Boolean' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska, false in Warsaw.<br/>
		/// </remarks>
		bool DimIconsAbove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DimIconsBelow: 'Boolean' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool DimIconsBelow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleUpIconsAbove: 'Boolean' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska, false in Warsaw.<br/>
		/// </remarks>
		bool ScaleUpIconsAbove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawAlternatePlayerIcon: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DrawAlternatePlayerIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideNametagOnVehicleForSelf: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool HideNametagOnVehicleForSelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalNameOffset: 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: -40 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int VerticalNameOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalDistanceOffset: 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: -20 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int VerticalDistanceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarWidth: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 74.0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float HealthBarWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarVerticalOffset: 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: -20 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int HealthBarVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarBgOpacity: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0.25 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float HealthBarBgOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarBgLineWidth: 'UInt32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 8 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint HealthBarBgLineWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarLineWidth: 'UInt32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 6 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint HealthBarLineWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtObjectRadiusMultiplier: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.8 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LookAtObjectRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinObjectLookAtRadius: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 25.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MinObjectLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudElementLookAtRadius: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float HudElementLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconScalingStartDistance: 'UInt32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 30 in Havana, Warsaw.<br/>
		/// </remarks>
		uint IconScalingStartDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconScalingStopDistance: 'UInt32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 150 in Havana, Warsaw.<br/>
		/// </remarks>
		uint IconScalingStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconMinScale: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0.5 in Havana, Warsaw.<br/>
		/// </remarks>
		float IconMinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconSpacingMultiplier: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float IconSpacingMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBehavior: 'UINametagBehavior' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior SquadBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImportantFriendlyBehavior: 'UINametagBehavior' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana, { CloseDistance: 30.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in PVZGW1, Warsaw, { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior ImportantFriendlyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImportantEnemyBehavior: 'UINametagBehavior' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { CloseDistance: 30.0, CarriableIconFarDistance: 31.0, CarriableIconPixelOffsetYClose: 0.0, CarriableIconPixelOffsetYFar: 0.0, MagneticToScreen: false, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } } in Havana.<br/>
		/// </remarks>
		IUINametagBehavior ImportantEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepairIconScale: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 1.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float RepairIconScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepairDirectionOffset: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 22.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float RepairDirectionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarSize: 'Vec2' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec2 HealthBarSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagDarkenColor: 'Vec3' in Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Tunguska.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IVec3 NameTagDarkenColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorMidPointVerticalOffset: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float AnchorMidPointVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagVerticalOffset: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 36.0 in Tunguska.<br/>
		/// </remarks>
		float NameTagVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagOpacity: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.25 in Tunguska.<br/>
		/// </remarks>
		float NameTagOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameTagLuminance: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.5 in Tunguska.<br/>
		/// </remarks>
		float NameTagLuminance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceOffset: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 2.0 in Tunguska.<br/>
		/// </remarks>
		float DistanceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularBarExpand: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 4.0 in Tunguska.<br/>
		/// </remarks>
		float CircularBarExpand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSpottedEnemyBehavior: 'UINametagBehavior' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { CloseDistance: 30.0, IconFadeStartDistance: 30.0, IconFadeStopDistance: 150.0, IconMinAlpha: 0.5, AnchorVerticalOffset: 2.0, KitIconScale: 1.0, IconScalingStartDistance: 30.0, IconScalingStopDistance: 150.0, IconMinScale: 0.5, MagneticToScreen: false, Occlude: true, DrawDirectionMarker: true, ScaleClippedIcon: false, Rotate: true, IconVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, NameVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, HealthVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } }, DistanceVisibility: { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } } in Tunguska.<br/>
		/// </remarks>
		IUINametagBehavior SquadSpottedEnemyBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
