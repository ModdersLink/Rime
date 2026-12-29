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
	/// JournalTaskReference, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IJournalTaskReference :
		IDataContainer
	{
		/// <remarks>
		/// Task: 'JournalEntryTaskPair' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { EntryHash: 0, TextHash: 0, TaskHash: 0 } in Contact, { EntryHash: 0, TaskHash: 0 } in DAI.<br/>
		/// </remarks>
		IJournalEntryTaskPair Task
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
