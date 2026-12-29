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
	/// WSPlayerLatencyNotificationSettings, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// Default of SystemSettings.Name: "WSPlayerLatencyNotification" in Whiteshark.<br/>
	/// </remarks>
	public interface IWSPlayerLatencyNotificationSettings :
		ISystemSettings
	{
		/// <remarks>
		/// LatencyLimits: 'UInt32[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<uint> LatencyLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
