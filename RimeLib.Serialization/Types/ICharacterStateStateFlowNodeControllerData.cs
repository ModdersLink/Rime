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
	/// CharacterStateStateFlowNodeControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateStateFlowNodeControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateStateFlowNodeControllerData.Transitions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITransitionCondition&gt;: 'TransitionCondition[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IMMTransitionCondition&gt;: 'MMTransitionCondition[]' from Kingston.<br/>
		/// </remarks>
		public union TransitionsUnion(IList<ITransitionCondition>, IList<IMMTransitionCondition>);

		/// <remarks>
		/// Transitions: 'TransitionCondition[]' in Casablanca, Incom, Walrus, 'MMTransitionCondition[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		TransitionsUnion Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelControllers: 'CharacterStateKeyframedChannelControllerData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateKeyframedChannelControllerData?> ChannelControllers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
