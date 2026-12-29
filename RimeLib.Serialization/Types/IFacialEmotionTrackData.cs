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
	/// FacialEmotionTrackData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IFacialEmotionTrackData :
		ILinkTrackData
	{
		/// <remarks>
		/// Keyframes: 'FacialEmotionTrackKeyframe[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IFacialEmotionTrackKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialEmotionsAsset: 'FacialEmotionsGlobalAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFacialEmotionsGlobalAsset? FacialEmotionsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
