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
	/// PerformancePrefabBlueprint, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPerformancePrefabBlueprint :
		ISpatialPrefabBlueprint
	{
		/// <remarks>
		/// Conversation: 'Conversation' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConversation? Conversation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyMemberPriorityList: 'PartyMemberData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPartyMemberData?> PartyMemberPriorityList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceLines: 'PerformanceLine[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPerformanceLine?> PerformanceLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
