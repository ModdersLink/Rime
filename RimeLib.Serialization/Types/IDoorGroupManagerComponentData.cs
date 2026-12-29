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
	/// DoorGroupManagerComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDoorGroupManagerComponentData :
		IComponentData
	{
		/// <remarks>
		/// DamageTriggerGroup: 'DoorDamageTriggerGroupData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { OwnedEntityData: null, GroupId: 0, _field_0xfc0f952f: 0, MemberCount: 0 } in Glacier.<br/>
		/// </remarks>
		IDoorDamageTriggerGroupData DamageTriggerGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialState: '_type_0x5b75528b' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InitialState: null, Members: null } in Glacier.<br/>
		/// </remarks>
		I_type_0x5b75528b InitialState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
