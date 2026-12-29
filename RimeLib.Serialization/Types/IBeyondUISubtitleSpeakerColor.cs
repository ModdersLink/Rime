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
	/// BeyondUISubtitleSpeakerColor, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IBeyondUISubtitleSpeakerColor
	{
		/// <remarks>
		/// Color: 'SpeakerColorValue' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { WhiteBGColor: { RawColor: { x: 0.0, y: 0.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" }, BlackBGColor: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } } in Beyond.<br/>
		/// </remarks>
		ISpeakerColorValue Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speaker: 'FC_ConversationCharacter' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFC_ConversationCharacter? Speaker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
