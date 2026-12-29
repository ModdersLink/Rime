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
	/// DiceAICommunicationSettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceAICommunicationSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CommunicationProcessorOverrides: 'GameModeCommunicationProcessorOverride[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IGameModeCommunicationProcessorOverride> CommunicationProcessorOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCommunicationProcessor: 'CommunicationProcessorData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ICommunicationProcessorData? DefaultCommunicationProcessor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
