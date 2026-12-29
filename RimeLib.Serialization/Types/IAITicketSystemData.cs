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
	/// AITicketSystemData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAITicketSystemData :
		IComponentEntityData
	{
		/// <remarks>
		/// GlobalTicketSourceData: 'AITicketSourceGroupData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TicketSourceOverrides: null } in Morrison.<br/>
		/// </remarks>
		IAITicketSourceGroupData GlobalTicketSourceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'AITicketSystemSettings' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAITicketSystemSettings? Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
