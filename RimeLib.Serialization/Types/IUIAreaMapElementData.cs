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
	/// UIAreaMapElementData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIAreaMapElementData :
		IBWUIElementEntityData
	{
		/// <remarks>
		/// OutlineRenderInfo: 'UIAreaMapElementRenderInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, Texture: null, TextureUVScale: 0.05, ProportionallyScaleTextureUVScale: true } in Morrison.<br/>
		/// </remarks>
		IUIAreaMapElementRenderInfo OutlineRenderInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockedRenderInfo: 'UIAreaMapElementRenderInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, Texture: null, TextureUVScale: 0.05, ProportionallyScaleTextureUVScale: true } in Morrison.<br/>
		/// </remarks>
		IUIAreaMapElementRenderInfo UnlockedRenderInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisitedRenderInfo: 'UIAreaMapElementRenderInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, Texture: null, TextureUVScale: 0.05, ProportionallyScaleTextureUVScale: true } in Morrison.<br/>
		/// </remarks>
		IUIAreaMapElementRenderInfo VisitedRenderInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowRenderInfo: 'UIAreaMapElementRenderInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, Texture: null, TextureUVScale: 0.05, ProportionallyScaleTextureUVScale: true } in Morrison.<br/>
		/// </remarks>
		IUIAreaMapElementRenderInfo ShadowRenderInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldLocation: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 WorldLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerAreaTypesToWidgets: 'UIAreaMapMarkerAreaTypeToWidget[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIAreaMapMarkerAreaTypeToWidget> MarkerAreaTypesToWidgets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapCursorWidget: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? MapCursorWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMarkerPinWidget: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? DefaultMarkerPinWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMarkerAreaWidget: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? DefaultMarkerAreaWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseTexture: 'SlicedTextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISlicedTextureAsset? NoiseTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMarkerWidget: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? DefaultMarkerWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseScreenCoord: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 MouseScreenCoord
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadKeyboardPanInput: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 PadKeyboardPanInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapScrollSpeed: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float MapScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerPullInputThreshold: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float MarkerPullInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerScale: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float MarkerScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraHeight: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 100.0 in Morrison.<br/>
		/// </remarks>
		float CameraHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenteringBehavior: 'UIAreaMapElementBehavior' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		UIAreaMapElementBehavior CenteringBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMarkerHeight: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 15.0 in Morrison.<br/>
		/// </remarks>
		float DefaultMarkerHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerHoverDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 50.0 in Morrison.<br/>
		/// </remarks>
		float MarkerHoverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomFactor: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float ZoomFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapType: 'UIAreaMapElementType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIAreaMapElementType MapType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideFloorIndex: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int OverrideFloorIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineWidth: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float OutlineWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerPullDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 100.0 in Morrison.<br/>
		/// </remarks>
		float MarkerPullDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalSafeZoneGutter: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float AdditionalSafeZoneGutter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMode: 'UIAreaMapInputMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		UIAreaMapInputMode InputMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineGlow: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float OutlineGlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerSnapDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float MarkerSnapDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerPullStrength: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float MarkerPullStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerFilter: 'UINavigationMapMarkerFilter' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1035085005 in Morrison.<br/>
		/// </remarks>
		UINavigationMapMarkerFilter MarkerFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseClickPanActive: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool MouseClickPanActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCameraRotation: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool EnableCameraRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseDown: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool MouseDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkersPullCursor: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool MarkersPullCursor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowCursor: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ShowCursor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProportionallyCounterScaleOutline: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ProportionallyCounterScaleOutline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
