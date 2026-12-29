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
	/// EventChallengeGroupStruct, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Roboto.<br/>
	/// </remarks>
	public interface IEventChallengeGroupStruct
	{
		/// <remarks>
		/// Challenges: 'EventChallengeStruct[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IEventChallengeStruct> Challenges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeDefinition: 'EventChallengeDefinition' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IEventChallengeDefinition? ChallengeDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
