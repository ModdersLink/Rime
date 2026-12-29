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
	/// BasicSquadActivityLauncherEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBasicSquadActivityLauncherEntityData :
		IActivityLauncherEntityData,
		ISquadActivityLauncherEntityData
	{
		/// <remarks>
		/// Squad: 'Squad' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TeamId: 0, SquadId: 0 } in Glacier.<br/>
		/// </remarks>
		new ISquad Squad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
