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
	/// UIPlayerBannerUnlockData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIPlayerBannerUnlockData :
		IDataContainer
	{
		/// <remarks>
		/// AssetGuid: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string AssetGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Banner: 'PlayerBanner' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPlayerBanner? Banner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
