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
	/// BFModBuilderAttachmentEnumValue, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFModBuilderAttachmentEnumValue :
		IModBuilderEnumValue
	{
		/// <remarks>
		/// AttachmentCategory: 'AttachmentCategoryAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAttachmentCategoryAsset? AttachmentCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'BFModBuilderAttachmentInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFModBuilderAttachmentInfo> Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
