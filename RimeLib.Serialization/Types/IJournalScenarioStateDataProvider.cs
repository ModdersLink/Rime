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
	/// JournalScenarioStateDataProvider, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IJournalScenarioStateDataProvider :
		IManagedPersistenceBoolProviderBase
	{
		/// <remarks>
		/// ScenarioDefinition: 'PersistenceDefinitionRuntimeRef_Shared' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { FamilyId: -1281570393, DefinitionId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceDefinitionRuntimeRef_Shared ScenarioDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InquiredState: 'EcoScenarioStateType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		EcoScenarioStateType InquiredState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
