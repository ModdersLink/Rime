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
	/// BWCSMAction_PlayFilteredConversationLine, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlayFilteredConversationLine :
		IBWCSMAction_PlayConversationLine
	{
		/// <remarks>
		/// FilterData: 'SoundsetFilterData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISoundsetFilterData?> FilterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
