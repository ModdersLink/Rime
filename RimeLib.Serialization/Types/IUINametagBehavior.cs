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
	/// UINametagBehavior, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Blittable | ValueType in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUINametagBehavior
	{
		/// <summary>
		/// The type of UINametagBehavior.IconVisibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIVisibilityConfiguration: 'UIVisibilityConfiguration' from Casablanca, Kingston.<br/>
		/// IUINametagVisibilityConfiguration: 'UINametagVisibilityConfiguration' from Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		public union IconVisibilityUnion(IUIVisibilityConfiguration, IUINametagVisibilityConfiguration);

		/// <summary>
		/// The type of UINametagBehavior.NameVisibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIVisibilityConfiguration: 'UIVisibilityConfiguration' from Casablanca, Kingston.<br/>
		/// IUINametagVisibilityConfiguration: 'UINametagVisibilityConfiguration' from Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		public union NameVisibilityUnion(IUIVisibilityConfiguration, IUINametagVisibilityConfiguration);

		/// <summary>
		/// The type of UINametagBehavior.HealthVisibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIVisibilityConfiguration: 'UIVisibilityConfiguration' from Casablanca, Kingston.<br/>
		/// IUINametagVisibilityConfiguration: 'UINametagVisibilityConfiguration' from Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		public union HealthVisibilityUnion(IUIVisibilityConfiguration, IUINametagVisibilityConfiguration);

		/// <summary>
		/// The type of UINametagBehavior.DistanceVisibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIVisibilityConfiguration: 'UIVisibilityConfiguration' from Casablanca, Kingston.<br/>
		/// IUINametagVisibilityConfiguration: 'UINametagVisibilityConfiguration' from Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		public union DistanceVisibilityUnion(IUIVisibilityConfiguration, IUINametagVisibilityConfiguration);

		/// <remarks>
		/// CriticalDistance: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float CriticalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseDistance: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30.0 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float CloseDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconFadeStartDistance: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 30.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconFadeStartDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconFadeStopDistance: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 150.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconFadeStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconMinAlpha: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconMinAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconManDownAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float IconManDownAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtObjectRadiusMultiplier: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float LookAtObjectRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinObjectLookAtRadius: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 25.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float MinObjectLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudElementLookAtRadius: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 30.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float HudElementLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorVerticalOffset: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 2.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float AnchorVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitIconScale: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float KitIconScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconScalingStartDistance: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 30.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconScalingStartDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconScalingStopDistance: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 150.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconScalingStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconMinScale: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float IconMinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextMinScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TextMinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveScaleValues: 'FloatCurve' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IFloatCurve? CurveScaleValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagneticToScreen: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool MagneticToScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Occlude: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool Occlude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccludeHealth: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OccludeHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccludeName: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OccludeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLookAtRadius: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool EnableLookAtRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSpottingLookAtTarget: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool EnableSpottingLookAtTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDirectionMarker: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DrawDirectionMarker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleClippedIcon: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ScaleClippedIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDistanceScaling: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OverrideDistanceScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotate: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool Rotate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston, 'UINametagVisibilityConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } in Havana, PVZGW1, Warsaw, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } in Tunguska.<br/>
		/// </remarks>
		IconVisibilityUnion IconVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForegroundIconVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston.<br/>
		/// </remarks>
		IUIVisibilityConfiguration ForegroundIconVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston.<br/>
		/// </remarks>
		IUIVisibilityConfiguration AnimationVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston, 'UINametagVisibilityConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } in Havana, PVZGW1, Warsaw, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } in Tunguska.<br/>
		/// </remarks>
		NameVisibilityUnion NameVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston, 'UINametagVisibilityConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } in Havana, PVZGW1, Warsaw, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } in Tunguska.<br/>
		/// </remarks>
		HealthVisibilityUnion HealthVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceVisibility: 'UIVisibilityConfiguration' in Casablanca, Kingston, 'UINametagVisibilityConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { LookAtVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, Visibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } } in Casablanca, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false } } in Havana, PVZGW1, Warsaw, { ClippedVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, LookAtVisibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false }, Visibility: { VisibleFar: false, VisibleCritical: false, VisibleClose: false } } in Kingston, { LookAtVisibility: { VisibleClose: false, VisibleFar: false }, Visibility: { VisibleClose: false, VisibleFar: false }, ClippedVisibility: { VisibleClose: false, VisibleFar: false } } in Tunguska.<br/>
		/// </remarks>
		DistanceVisibilityUnion DistanceVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarriableIconFarDistance: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 31.0 in Havana.<br/>
		/// </remarks>
		float CarriableIconFarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarriableIconPixelOffsetYClose: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float CarriableIconPixelOffsetYClose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarriableIconPixelOffsetYFar: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float CarriableIconPixelOffsetYFar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
