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
	/// SpartaPresenceBackendData, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISpartaPresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// Services: 'SpartaPs4Service[]' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ISpartaPs4Service> Services
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
