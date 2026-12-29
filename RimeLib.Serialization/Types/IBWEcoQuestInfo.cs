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
	/// BWEcoQuestInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWEcoQuestInfo :
		IEcoQuestInfo
	{
		/// <remarks>
		/// QuestJournalReference: 'JournalAssetReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PrimaryId: { ContentType: null, ContentId: { Id: 0 } }, OwnedReferences: null, SharedReferences: null } in Morrison.<br/>
		/// </remarks>
		IJournalAssetReference QuestJournalReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionStartPointNames: 'TransitionStartPointName[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITransitionStartPointName> TransitionStartPointNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
