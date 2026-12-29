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
	/// PresenceGamegroupServiceData, declared in Casablanca, Contact, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IPresenceGamegroupServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// MaxParticipants: 'Int32' in Contact, Genesis, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2.<br/>
		/// Default: 8 in Contact, Genesis, PVZGW2.<br/>
		/// </remarks>
		int MaxParticipants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoinGameSessionAfterGamegroup: 'Boolean' in Contact, Genesis, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2.<br/>
		/// Default: true in Contact, Genesis, PVZGW2.<br/>
		/// </remarks>
		bool JoinGameSessionAfterGamegroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
