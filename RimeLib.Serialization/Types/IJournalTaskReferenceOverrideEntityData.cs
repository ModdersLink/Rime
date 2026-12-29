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
	/// JournalTaskReferenceOverrideEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IJournalTaskReferenceOverrideEntityData :
		IEntityData
	{
		/// <remarks>
		/// JournalTasks: 'JournalTaskReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IJournalTaskReference?> JournalTasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
