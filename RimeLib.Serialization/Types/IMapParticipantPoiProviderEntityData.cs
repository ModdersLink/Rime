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
	/// MapParticipantPoiProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapParticipantPoiProviderEntityData :
		IMapPointOfInterestProviderEntityData
	{
		/// <remarks>
		/// HumanPlayerPoiBlueprint: 'Blueprint' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IBlueprint? HumanPlayerPoiBlueprint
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
		/// FadeInDistance: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 50.0 in Genesis.<br/>
		/// </remarks>
		float FadeInDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool LocalParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool AIParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool GenericParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayersParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool HumanPlayersParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo LocalParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo AIParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo GenericParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayerParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo HumanPlayerParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacerInGroupParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo RacerInGroupParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveCopParticipantPresentatinInfo: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo ActiveCopParticipantPresentatinInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacersInGroupParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool RacersInGroupParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveCopsParticipantClampToEdge: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool ActiveCopsParticipantClampToEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyShowParticipantsVisibleToPlayer: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool OnlyShowParticipantsVisibleToPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalParticipantPoiData: 'ParticipantPoiData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { InfoPanelBlueprint: null, PoiBlueprint: null, RoutingToAllowed: false, MarkAllowed: false, AlwaysClamp: false, SelectingAllowed: false, InspectAllowed: false } in Roboto.<br/>
		/// </remarks>
		IParticipantPoiData LocalParticipantPoiData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagMappings: 'VehicleTagToWidgetMapping[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IVehicleTagToWidgetMapping> TagMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
