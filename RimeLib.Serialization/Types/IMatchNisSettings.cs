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
	/// MatchNisSettings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IMatchNisSettings :
		IDataContainer
	{
		/// <remarks>
		/// ChoreoSetup: 'ChoreoSetup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { UseTunnelScene: true, UseTeamPhoto: false, UseAnthemIdle: false, UseBallPlinth: false, UseKidsInIntro: false } in FC25, FC26.<br/>
		/// </remarks>
		IChoreoSetup ChoreoSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
