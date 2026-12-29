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
	/// UISimpleListItem, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUISimpleListItem :
		IUISimpleStateSelectorChildItem,
		IDataContainer
	{
		/// <summary>
		/// The type of UISimpleListItem.Image, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from Contact.<br/>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Morrison.<br/>
		/// </remarks>
		public union ImageUnion(ITextureAsset?, ITextureBaseAsset?);

		/// <remarks>
		/// UserDataString: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string UserDataString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserDataInt: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		int UserDataInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceListIndex: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		int SourceListIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in Contact, 'TextureBaseAsset' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		ImageUnion Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasImage: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool HasImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNew: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool IsNew
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsChecked: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool IsChecked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		new string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintOverride: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? BlueprintOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSelectable: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		new bool IsSelectable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsVisible: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		new bool IsVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
