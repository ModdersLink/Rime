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
	/// UIButtonsTextureAtlasAsset, declared in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIButtonsTextureAtlasAsset :
		IAsset
	{
		/// <remarks>
		/// AxesTextures: 'UIAxesButtonTexture[]' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUIAxesButtonTexture> AxesTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadTextures: 'UIPadButtonTexture[]' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUIPadButtonTexture> PadTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XenonOverrideTextures: 'UIPlatformOverrideTextures' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { AxesTextures: null, PadTextures: null } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIPlatformOverrideTextures XenonOverrideTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ps3OverrideTextures: 'UIPlatformOverrideTextures' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { AxesTextures: null, PadTextures: null } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIPlatformOverrideTextures Ps3OverrideTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4aOverrideTextures: 'UIPlatformOverrideTextures' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { AxesTextures: null, PadTextures: null } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIPlatformOverrideTextures Gen4aOverrideTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gen4bOverrideTextures: 'UIPlatformOverrideTextures' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { AxesTextures: null, PadTextures: null } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIPlatformOverrideTextures Gen4bOverrideTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeysTextures: 'UIKeysButtonTexture[]' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUIKeysButtonTexture> KeysTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseTextures: 'UIMouseButtonTexture[]' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUIMouseButtonTexture> MouseTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeysTexturesByLanguage: 'UIKeysButtonTextureByLanguage[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IUIKeysButtonTextureByLanguage> KeysTexturesByLanguage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmptyIconTexture: 'UITextureAtlasInfo' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo EmptyIconTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureAtlas: 'TextureAsset' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITextureAsset? TextureAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDemandEnable: 'Boolean' in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, PVZGW1, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool OnDemandEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EchapKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo EchapKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EspaceKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo EspaceKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo FinKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrigineKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo OrigineKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerrNumKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo VerrNumKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PageSuivKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo PageSuivKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PagePrecKeyTexture: 'UITextureAtlasInfo' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUITextureAtlasInfo PagePrecKeyTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTexture: 'UITextureAtlasInfo' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MinUv: { x: 0.0, y: 0.0 }, MaxUv: { x: 0.0, y: 0.0 } } in Havana.<br/>
		/// </remarks>
		IUITextureAtlasInfo OverrideTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
