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
	/// AITicketSystemSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAITicketSystemSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultTicketType: 'AITicketType' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		IAITicketType DefaultTicketType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
