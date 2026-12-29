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
	/// ManagedPersistenceNestedJournalInstanceIdProvider, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IManagedPersistenceNestedJournalInstanceIdProvider :
		IManagedPersistenceJournalInstanceIdProviderBase
	{
		/// <remarks>
		/// InnerJournalInstanceIdProvider: 'ManagedPersistenceJournalInstanceIdProviderBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IManagedPersistenceJournalInstanceIdProviderBase? InnerJournalInstanceIdProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceDefinition: 'PersistenceDefinitionRuntimeRef_Shared' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { FamilyId: -1281570393, DefinitionId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceDefinitionRuntimeRef_Shared PersistenceDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
