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
	/// BWCSMAction_ReleaseAITicket, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 1 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ReleaseAITicket :
		IBWCSMAction
	{
		/// <remarks>
		/// TicketLimboTime: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? TicketLimboTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketType: 'AITicketType' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		IAITicketType TicketType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
