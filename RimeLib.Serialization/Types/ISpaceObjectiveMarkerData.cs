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
	/// SpaceObjectiveMarkerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISpaceObjectiveMarkerData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DestinationObjectives: 'DestinationObjectives[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IDestinationObjectives> DestinationObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalPathJournalCategory: 'JournalSystemCategory' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IJournalSystemCategory? CriticalPathJournalCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
