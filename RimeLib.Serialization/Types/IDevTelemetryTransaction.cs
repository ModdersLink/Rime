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
	/// DevTelemetryTransaction, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IDevTelemetryTransaction :
		ITelemetryTransaction
	{
		/// <remarks>
		/// BuildInfo: 'DevTelemetryBuildInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { BuildId: 0, BuiltBy: "", BuildDate: "", BuildTime: "", BranchName: "", Platform: "", Configuration: "", UserType: 0 } in NFS12.<br/>
		/// </remarks>
		IDevTelemetryBuildInfo BuildInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
