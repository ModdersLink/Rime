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
	/// ExternalPersistenceConditionOverrideEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IExternalPersistenceConditionOverrideEntityData :
		IExternalConditionOverrideEntityData
	{
		/// <remarks>
		/// DefinitionId: 'PersistenceDefinitionId' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PersonaId: 0, FamilyId: -1281570393, DefinitionId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceDefinitionId DefinitionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'PersistencePropertyId' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PropertyId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistencePropertyId PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NegateValue: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool NegateValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
