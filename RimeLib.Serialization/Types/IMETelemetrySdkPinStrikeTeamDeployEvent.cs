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
	/// METelemetrySdkPinStrikeTeamDeployEvent, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMETelemetrySdkPinStrikeTeamDeployEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// striketeam_deploy: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string striketeam_deploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
