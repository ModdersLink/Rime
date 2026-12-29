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
	/// AICSMAction_GiveDroneMiningOrder, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAICSMAction_GiveDroneMiningOrder :
		IMECSMServerAction
	{
		/// <remarks>
		/// PartyMemberFilter: 'PartyMemberFilterWrapper' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Filter: 0 } in Contact.<br/>
		/// </remarks>
		IPartyMemberFilterWrapper PartyMemberFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractableType: 'InteractableType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		InteractableType InteractableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
