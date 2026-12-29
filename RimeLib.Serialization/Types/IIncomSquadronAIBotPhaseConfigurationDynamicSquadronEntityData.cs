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
	/// IncomSquadronAIBotPhaseConfigurationDynamicSquadronEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of IncomSquadronAISquadronEntityData.StartEnabled: false in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAIBotPhaseConfigurationDynamicSquadronEntityData :
		IIncomSquadronAIDynamicSquadronEntityData
	{
		/// <remarks>
		/// StarshipEntries: 'IncomSquadronAIBotPhaseConfigurationSquadronStarshipEntryData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IIncomSquadronAIBotPhaseConfigurationSquadronStarshipEntryData> StarshipEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
