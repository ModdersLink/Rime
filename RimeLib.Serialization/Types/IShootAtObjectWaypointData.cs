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
	/// ShootAtObjectWaypointData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IShootAtObjectWaypointData :
		IWaypointData
	{
		/// <remarks>
		/// ShootAtObjectTask: 'ShootAtObjectTaskData' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IShootAtObjectTaskData ShootAtObjectTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseTask: 'AILocoBaseTaskData' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAILocoBaseTaskData BaseTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
