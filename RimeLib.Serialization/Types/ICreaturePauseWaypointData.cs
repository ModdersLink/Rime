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
	/// CreaturePauseWaypointData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICreaturePauseWaypointData :
		ICreatureMoveWaypointData
	{
		/// <remarks>
		/// PauseSettingsForSlowSpeed: 'CreaturePauseData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { Probability: 1.0, MinimumDuration: 3.0, MaximumDuration: 5.0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICreaturePauseData PauseSettingsForSlowSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseSettingsForFastSpeed: 'CreaturePauseData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { Probability: 1.0, MinimumDuration: 3.0, MaximumDuration: 5.0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICreaturePauseData PauseSettingsForFastSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
