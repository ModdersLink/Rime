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
	/// UIMetadataValueOptionPreview, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IUIMetadataValueOptionPreview :
		IUIMetadataValueBase
	{
		/// <remarks>
		/// Items: 'UIMetadataOptionPreviewItem[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IUIMetadataOptionPreviewItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionStringId: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string DescriptionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewTexture: 'TextureBaseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ITextureBaseAsset? PreviewTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
