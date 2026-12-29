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
	/// OpenAppMessageAttachment, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IOpenAppMessageAttachment :
		IMessageAttachmentAsset
	{
		/// <remarks>
		/// ApplicationPayload: 'AppItemAsset' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IAppItemAsset? ApplicationPayload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
