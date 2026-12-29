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
	/// BFSpartaStreamingInstallStateChangedMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaStreamingInstallStateChangedMessage :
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
	}
}
