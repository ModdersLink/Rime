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
	/// FootballAudioUISoundStyleCollection, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballAudioUISoundStyleCollection :
		IAsset
	{
		/// <remarks>
		/// DefaultStyle: 'FootballAudioUISoundStyle' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFootballAudioUISoundStyle? DefaultStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Styles: 'FootballAudioUISoundStyle[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballAudioUISoundStyle?> Styles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
