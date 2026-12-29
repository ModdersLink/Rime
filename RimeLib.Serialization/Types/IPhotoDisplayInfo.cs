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
	/// PhotoDisplayInfo, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IPhotoDisplayInfo :
		IDataContainer
	{
		/// <remarks>
		/// Timestamp: 'Int64' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		long Timestamp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentPath: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string ContentPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailPath: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string ThumbnailPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetadataList: 'MetadataDisplayInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IMetadataDisplayInfo> MetadataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhotoTexture: 'TextureBaseAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ITextureBaseAsset? PhotoTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Guid' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25.<br/>
		/// </remarks>
		Guid Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'UInt16' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		ushort Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'UInt16' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		ushort Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
