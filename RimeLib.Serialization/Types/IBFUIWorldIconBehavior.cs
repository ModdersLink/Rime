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
	/// BFUIWorldIconBehavior, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFUIWorldIconBehavior :
		IUIWorldIconBehavior
	{
		/// <remarks>
		/// ForegroundFadeConfig: 'UIWorldIconFadeConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, CurveFadeValues: null, CurveLookAtFadeValues: null, OverrideZoneScaling: false } in Casablanca, { CurveLookAtFadeValues: null, CurveFadeValues: null, ZoneFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, ZoneLookAtFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, OverrideZoneScaling: false } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration ForegroundFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundFadeConfig: 'UIWorldIconFadeConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, CurveFadeValues: null, CurveLookAtFadeValues: null, OverrideZoneScaling: false } in Casablanca, { CurveLookAtFadeValues: null, CurveFadeValues: null, ZoneFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, ZoneLookAtFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, OverrideZoneScaling: false } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration BackgroundFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelFadeConfig: 'UIWorldIconFadeConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, CurveFadeValues: null, CurveLookAtFadeValues: null, OverrideZoneScaling: false } in Casablanca, { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } } in Havana, PVZGW1, Tunguska, Warsaw, { CurveLookAtFadeValues: null, CurveFadeValues: null, ZoneFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, ZoneLookAtFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, OverrideZoneScaling: false } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration LabelFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFadeConfig: 'UIWorldIconFadeConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, CurveFadeValues: null, CurveLookAtFadeValues: null, OverrideZoneScaling: false } in Casablanca, { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } } in Havana, PVZGW1, Tunguska, Warsaw, { CurveLookAtFadeValues: null, CurveFadeValues: null, ZoneFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, ZoneLookAtFadeValues: { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 }, OverrideZoneScaling: false } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration DistanceFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomZoneDistanceConfig: 'UIWorldZoneDistanceConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 0.0 } in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIWorldZoneDistanceConfiguration CustomZoneDistanceConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleZone: 'UIWorldZoneType' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 2 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		UIWorldZoneType ScaleZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowestScale: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.5 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LowestScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleDistance: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 300.0 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ScaleDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconTextScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float IconTextScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleOnMinimap: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool VisibleOnMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagneticToMinimap: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool MagneticToMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleOnScreen: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool VisibleOnScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagneticToScreen: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool MagneticToScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleBehind: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool VisibleBehind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleOnDeploy: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool VisibleOnDeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleOrderIcon: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ScaleOrderIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomZoneDistance: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool UseCustomZoneDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconFadeConfig: 'UIWorldIconFadeConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration IconFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressFadeConfig: 'UIWorldIconFadeConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { ZoneFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 }, ZoneLookAtFadeValues: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIWorldIconFadeConfiguration ProgressFadeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightIndicator: 'UIHeightIndicator' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIHeightIndicator? HeightIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
