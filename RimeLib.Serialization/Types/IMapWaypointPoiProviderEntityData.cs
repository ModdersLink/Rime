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
	/// MapWaypointPoiProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapWaypointPoiProviderEntityData :
		IMapPointOfInterestProviderEntityData
	{
		/// <summary>
		/// The type of MapWaypointPoiProviderEntityData.NumberToDraw, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Genesis.<br/>
		/// uint: 'UInt32' from Roboto.<br/>
		/// </remarks>
		public union NumberToDrawUnion(int, uint);

		/// <remarks>
		/// NumberToDraw: 'Int32' in Genesis, 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 2 in Genesis, Roboto.<br/>
		/// </remarks>
		NumberToDrawUnion NumberToDraw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampSettings: 'ClampToEdgeSettings' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { MinScale: 0.5, MinScaleDistance: 1000.0, AlphaClamped: 1.0, ScaleClampedIcons: true } in Genesis.<br/>
		/// </remarks>
		IClampToEdgeSettings ClampSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUniqueNextWaypointIcon: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool UseUniqueNextWaypointIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUniqueFinishIcon: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool UseUniqueFinishIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUniqueLapFinishIcon: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool UseUniqueLapFinishIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopDrawingWhenOutOfBounds: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: true in Genesis.<br/>
		/// </remarks>
		bool StopDrawingWhenOutOfBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool ClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralWaypointIcon: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo GeneralWaypointIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextWaypointIcon: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo NextWaypointIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishIcon: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo FinishIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LapFinishIcon: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo LapFinishIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LapFinishIconBlueprint: 'RimeWidgetBlueprint' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? LapFinishIconBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishIconBlueprint: 'RimeWidgetBlueprint' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? FinishIconBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralWaypointBlueprint: 'RimeWidgetBlueprint' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? GeneralWaypointBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoiClampSettings: 'WaypointPoiClampSettings' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		WaypointPoiClampSettings PoiClampSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyDrawCurrentLap: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool OnlyDrawCurrentLap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
