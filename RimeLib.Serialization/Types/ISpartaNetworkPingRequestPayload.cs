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
	/// SpartaNetworkPingRequestPayload, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ISpartaNetworkPingRequestPayload :
		ISpartaPayload
	{
		/// <remarks>
		/// Targets: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsQos: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsQos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
