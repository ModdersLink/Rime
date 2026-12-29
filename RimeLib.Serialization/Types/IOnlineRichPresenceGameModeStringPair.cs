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
	/// OnlineRichPresenceGameModeStringPair, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IOnlineRichPresenceGameModeStringPair :
		IDataContainer
	{
		/// <remarks>
		/// RichPresenceString: 'OnlineRichPresenceString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IOnlineRichPresenceString? RichPresenceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
