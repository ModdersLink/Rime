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
	/// BFSpartaStreamingInstallStateResponseMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaStreamingInstallStateResponseMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// StreamingInstall: 'BFSpartaStreamingInstallStateData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { InstallProgress: 100.0, SubscriptionStateInfo: null, IsInstalling: false, IsMpInstalled: false } in Casablanca.<br/>
		/// </remarks>
		IBFSpartaStreamingInstallStateData StreamingInstall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsValid: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
