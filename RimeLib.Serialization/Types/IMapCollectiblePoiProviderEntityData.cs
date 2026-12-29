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
	/// MapCollectiblePoiProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapCollectiblePoiProviderEntityData :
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
		/// CountCollectedPois: 'Int32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		int CountCollectedPois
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
		/// ShowNotCollectedPois: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: true in Genesis, Roboto.<br/>
		/// </remarks>
		bool ShowNotCollectedPois
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowCollectedPois: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: true in Genesis, Roboto.<br/>
		/// </remarks>
		bool ShowCollectedPois
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicGameplayTag: 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayTag? DynamicGameplayTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBaseState: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool OverrideBaseState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
