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
	/// Tile, declared in Excalibur, FC25, FC26, Genesis, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Morrison, Roboto, Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ITile :
		IDataContainer
	{
		/// <summary>
		/// The type of Tile.Texture, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUITiledTextureTile?: 'UITiledTextureTile' from Excalibur, Morrison, Roboto.<br/>
		/// ITextureAsset?: 'TextureAsset' from Genesis.<br/>
		/// </remarks>
		public union TextureUnion(IUITiledTextureTile?, ITextureAsset?);

		/// <remarks>
		/// NormalizedRect: 'Vec4' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IVec4 NormalizedRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'UITiledTextureTile' in Excalibur, Morrison, Roboto, 'TextureAsset' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		TextureUnion Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdChildIndex: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -1 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int ThirdChildIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstChildIndex: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -1 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int FirstChildIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalIndex: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint HorizontalIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentIndex: 'Int32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: -1 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		int ParentIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipLevel: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint MipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalIndex: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint VerticalIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Streamed: 'Boolean' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: false in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		bool Streamed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dest: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string Dest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Desc: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string Desc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
