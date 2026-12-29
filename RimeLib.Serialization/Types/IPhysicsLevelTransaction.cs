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
	/// PhysicsLevelTransaction, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IPhysicsLevelTransaction :
		ITelemetryTransaction
	{
		/// <remarks>
		/// LevelInfo: 'PhysicsLevelInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { LevelName: "", CarName: "", HasTraffic: 0, HasAI: 0, AIDifficulty: 0, HandlingDifficulty: 0, MinPlayers: 0, MaxPlayers: 0, RaceID: 0 } in NFS12.<br/>
		/// </remarks>
		IPhysicsLevelInfo LevelInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildInfo: 'PhysicsBuildInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { BuildId: 0, BuiltBy: "", BuildDate: "", BuildTime: "", BranchName: "", Platform: "", Configuration: "" } in NFS12.<br/>
		/// </remarks>
		IPhysicsBuildInfo BuildInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
