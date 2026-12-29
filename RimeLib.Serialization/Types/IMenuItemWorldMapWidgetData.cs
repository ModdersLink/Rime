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
	/// MenuItemWorldMapWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMenuItemWorldMapWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of MenuItemWorldMapWidgetData.ZoomInAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union ZoomInActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of MenuItemWorldMapWidgetData.ZoomOutAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union ZoomOutActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of MenuItemWorldMapWidgetData.DefaultZoomLevel, which differs between games.
		/// </summary>
		/// <remarks>
		/// MapZoomLevel: 'MapZoomLevel' from Genesis.<br/>
		/// int: 'Int32' from Roboto.<br/>
		/// </remarks>
		public union DefaultZoomLevelUnion(MapZoomLevel, int);

		/// <remarks>
		/// BlendMode: 'UIBlendMode' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		UIBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapColor: 'Vec3' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Genesis.<br/>
		/// </remarks>
		IVec3 MapColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanningExtremesNormalized: 'Vec4' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Genesis.<br/>
		/// </remarks>
		IVec4 PanningExtremesNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorAbsoluteDeadZoneMargins: 'Vec4' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Genesis, Roboto.<br/>
		/// </remarks>
		IVec4 CursorAbsoluteDeadZoneMargins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorPreferedDeadZoneMargins: 'Vec4' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Genesis, Roboto.<br/>
		/// </remarks>
		IVec4 CursorPreferedDeadZoneMargins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorStartPosWorldSpace: 'Vec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Roboto.<br/>
		/// </remarks>
		IVec3 CursorStartPosWorldSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapAlpha: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float MapAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivatePointAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction ActivatePointAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveUpAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction MoveUpAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveDownAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction MoveDownAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveLeftAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction MoveLeftAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveRightAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction MoveRightAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseMapAction: 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		UIInputAction CloseMapAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorPanControl: 'PadStick' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, Roboto.<br/>
		/// </remarks>
		PadStick CursorPanControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorSpeed: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 500.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float CursorSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapSpeed: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 10.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float SnapSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractDistanceSquared: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float AttractDistanceSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectableDistanceSquared: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float SelectableDistanceSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapDistanceSquared: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float SnapDistanceSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopToCenterInMeters: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1000.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float TopToCenterInMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		ZoomInActionUnion ZoomInAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomOutAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		ZoomOutActionUnion ZoomOutAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomControl: 'PadStick' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 2 in Genesis, Roboto.<br/>
		/// </remarks>
		PadStick ZoomControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomSpeedMinMed: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float ZoomSpeedMinMed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomSpeedMedMax: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float ZoomSpeedMedMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxZoom: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float MaxZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedZoom: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.7 in Genesis.<br/>
		/// </remarks>
		float MedZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinZoom: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.35 in Genesis.<br/>
		/// </remarks>
		float MinZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultZoomLevel: 'MapZoomLevel' in Genesis, 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, 0 in Roboto.<br/>
		/// </remarks>
		DefaultZoomLevelUnion DefaultZoomLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextMenuOpen: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool ContextMenuOpen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomSpeeds: 'Float32[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<float> ZoomSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoiSnapRadiuses: 'PoiSnapRadius[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IPoiSnapRadius> PoiSnapRadiuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevels: 'Float32[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<float> ZoomLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetMarkerAction: 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		EntryInputAction SetMarkerAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomStreamSettings: 'TiledTextureStreamSettings' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		TiledTextureStreamSettings ZoomStreamSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPoisPlacedAnywhere: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool AllowPoisPlacedAnywhere
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
