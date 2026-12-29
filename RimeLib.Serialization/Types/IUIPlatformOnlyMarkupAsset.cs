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
	/// UIPlatformOnlyMarkupAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of UIStringMarkupAsset.RequiresClosingTag: true in DAI.<br/>
	/// </remarks>
	public interface IUIPlatformOnlyMarkupAsset :
		IUIStringMarkupAsset
	{
		/// <remarks>
		/// Platforms: 'GamePlatform[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<GamePlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Not: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Not
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
