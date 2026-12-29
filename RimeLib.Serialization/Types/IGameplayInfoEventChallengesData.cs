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
	/// GameplayInfoEventChallengesData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGameplayInfoEventChallengesData :
		IGameplayInfoData
	{
		/// <remarks>
		/// ChallengeGroups: 'EventChallengeGroupStruct[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IEventChallengeGroupStruct> ChallengeGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
