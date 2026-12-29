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
	/// VoiceLinePlayerAbilityAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IVoiceLinePlayerAbilityAsset :
		IBasicPlayerAbilityAsset
	{
		/// <remarks>
		/// VoiceLines: 'VoiceLineAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IVoiceLineAsset?> VoiceLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
