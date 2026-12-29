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
	/// ExcludedJournalTask, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExcludedJournalTask :
		IDataContainer
	{
		/// <remarks>
		/// ParentReference: 'JournalAndTasksReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IJournalAndTasksReference? ParentReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaskHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint TaskHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
