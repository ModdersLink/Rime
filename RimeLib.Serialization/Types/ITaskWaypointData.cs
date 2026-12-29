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
	/// TaskWaypointData, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact.<br/>
	/// </remarks>
	public interface ITaskWaypointData :
		IMoveWaypointData
	{
		/// <remarks>
		/// TasksOnReached: 'WaypointTask[]' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IList<IWaypointTask?> TasksOnReached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
