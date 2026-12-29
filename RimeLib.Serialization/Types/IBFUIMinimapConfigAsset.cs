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
	/// BFUIMinimapConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIMinimapConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MinimapHeightConfig: 'BFUIMinimapHeightConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NavalVehicleTags: null, AirVehicleTags: null, PlayerIndoor: { CameraForwardAngle: 5.0, Height: 75.0 }, PlayerOutdoor: { CameraForwardAngle: 10.0, Height: 160.0 }, NavalVehicle: { CameraForwardAngle: 5.0, Height: 300.0 }, MortarStrike: { CameraForwardAngle: 0.0, Height: 100.0 }, GroundVehicle: { CameraForwardAngle: 5.0, Height: 300.0 }, AirVehicle: { CameraForwardAngle: 0.0, Height: 300.0 }, TransitionAnimTime: 0.5 } in Glacier.<br/>
		/// </remarks>
		IBFUIMinimapHeightConfig MinimapHeightConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInteriorZoom: 'ProfileOptionDataBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataBool? EnableInteriorZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1e88d22c: 'ProfileOptionDataBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionDataBool? _field_0x1e88d22c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapLevelConfig: 'BFUIMinimapLevelConfig[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIMinimapLevelConfig> MinimapLevelConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbab4c540: '_type_0xb563deb4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Sector: { GradientHeight: 3.0, pathSegmentLength: 40.0, OutlineHeight: 0.45, OutlineWidth: 0.45 }, POIHighlight: { GradientHeight: 3.0, pathSegmentLength: 40.0, OutlineHeight: 0.45, OutlineWidth: 0.45 }, CapturePoint: { GradientHeight: 3.0, pathSegmentLength: 40.0, OutlineHeight: 0.45, OutlineWidth: 0.45 }, SectorHQ: { GradientHeight: 3.0, pathSegmentLength: 40.0, OutlineHeight: 0.45, OutlineWidth: 0.45 } } in Glacier.<br/>
		/// </remarks>
		I_type_0xb563deb4 _field_0xbab4c540
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapInteriorConfig: 'BFUIMinimapInteriorConfig' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x954f12fe: 0.0, TransitionAnimTime: 0.33, _field_0x3864448f: 0.0, InteriorFadeIn: 1.0, _field_0xa1efbda9: 1.0 } in Glacier.<br/>
		/// </remarks>
		IBFUIMinimapInteriorConfig MinimapInteriorConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BigmapNavigationConfig: 'BFUIBigmapNavigationConfig' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PanningSensitivity: 4.0, EdgePanningThreshold: 0.1, ZoomTransitionAnimTime: 0.5, _field_0x2278be07: 1.3 } in Glacier.<br/>
		/// </remarks>
		IBFUIBigmapNavigationConfig BigmapNavigationConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
