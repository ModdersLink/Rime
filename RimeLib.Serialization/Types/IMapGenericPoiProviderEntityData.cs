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
	/// MapGenericPoiProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapGenericPoiProviderEntityData :
		IMapPointOfInterestProviderEntityData,
		IMapInteractivePoiProviderEntityData
	{
		/// <remarks>
		/// PoiBlueprint: 'Blueprint' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IBlueprint? PoiBlueprint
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
		/// DrawWithMapTransform: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		new bool DrawWithMapTransform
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
		/// OnlyShowFilteredPOIs: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool OnlyShowFilteredPOIs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyClampFilteredPOIs: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool OnlyClampFilteredPOIs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'MapIconPresentationInfo' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { SizeSettings: { IconRectOffsets: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, DrawSizeMode: 0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, HighlightedColor: { x: 1.0, y: 1.0, z: 1.0 }, PressedColor: { x: 1.0, y: 1.0, z: 1.0 }, TextureReference: { Texture: "" }, HighlightedTextureReference: { Texture: "" }, PressedTextureReference: { Texture: "" }, Alpha: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMapIconPresentationInfo Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterCollectibles: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool FilterCollectibles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyShowCollectedPOIs: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool OnlyShowCollectedPOIs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupSortingKey: 'GameplayInfoKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoKeyAsset? GroupSortingKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupTag: 'GameplayInfoKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoKeyAsset? GroupTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideEventsUnlockCollection: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool OverrideEventsUnlockCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
