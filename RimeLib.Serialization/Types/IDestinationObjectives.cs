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
	/// DestinationObjectives, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IDestinationObjectives
	{
		/// <remarks>
		/// Destination: 'DestinationData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDestinationData? Destination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Journals: 'JournalAndTasksReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IJournalAndTasksReference?> Journals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tasks: 'JournalTaskReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IJournalTaskReference?> Tasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
