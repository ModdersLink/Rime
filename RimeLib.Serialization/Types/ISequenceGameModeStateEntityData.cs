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
	/// SequenceGameModeStateEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISequenceGameModeStateEntityData :
		IGameModeStateEntityData,
		IParticipantStateEntityData
	{
		/// <remarks>
		/// SequenceId: 'StateSequenceId' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IStateSequenceId? SequenceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
