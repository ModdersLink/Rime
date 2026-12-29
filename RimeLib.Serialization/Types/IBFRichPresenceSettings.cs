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
	/// BFRichPresenceSettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFRichPresenceSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of BFRichPresenceSettings.GameModeData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IRichPresenceGameModeDataAsset?&gt;: 'RichPresenceGameModeDataAsset[]' from Glacier.<br/>
		/// IRichPresenceGameModeDataAsset?: 'RichPresenceGameModeDataAsset' from Kingston.<br/>
		/// </remarks>
		public union GameModeDataUnion(IList<IRichPresenceGameModeDataAsset?>, IRichPresenceGameModeDataAsset?);

		/// <remarks>
		/// GameModeData: 'RichPresenceGameModeDataAsset[]' in Glacier, 'RichPresenceGameModeDataAsset' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		GameModeDataUnion GameModeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodeStrings: 'CodeStringsDataAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICodeStringsDataAsset? CodeStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'RichPresenceDataAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IRichPresenceDataAsset?> Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
