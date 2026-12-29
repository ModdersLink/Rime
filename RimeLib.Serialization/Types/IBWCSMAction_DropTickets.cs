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
	/// BWCSMAction_DropTickets, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_DropTickets :
		IBWCSMAction
	{
		/// <remarks>
		/// TicketTypes: 'BWTicketTypes[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<BWTicketTypes> TicketTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropAllTickets: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool DropAllTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
