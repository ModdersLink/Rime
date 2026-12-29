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
	/// PoiAttachmentAsset, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IPoiAttachmentAsset :
		IMessageAttachmentAsset
	{
		/// <remarks>
		/// DescriptionStringId: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string DescriptionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'GameModeId' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IGameModeId? Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
