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
	/// CheckQuestStatusEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ICheckQuestStatusEntityData :
		IPersistenceDefinitionProviderEntityData
	{
		/// <remarks>
		/// InstanceDataKey: 'PersistenceKeyPinType' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { HandleAnchor: null, HandleFamilyId: -1281570393, HandleState: 0, HandleDefId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceKeyPinType InstanceDataKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint QuestId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
