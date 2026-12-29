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
	/// PlaylistListsEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IPlaylistListsEntityData :
		IEntityData
	{
		/// <remarks>
		/// BoostedColourValue: 'ColorListValue' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Excalibur.<br/>
		/// </remarks>
		IColorListValue BoostedColourValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostedTextColourValue: 'ColorListValue' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Excalibur.<br/>
		/// </remarks>
		IColorListValue BoostedTextColourValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostedTextColour: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 BoostedTextColour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostedColour: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 BoostedColour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostXPSid: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string BoostXPSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemixerAssets: 'RemixerLinkedAssets' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRemixerLinkedAssets? RemixerAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostCashSid: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string BoostCashSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostCashAndXPSid: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string BoostCashAndXPSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileTexture: 'TextureAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ITextureAsset? TileTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
