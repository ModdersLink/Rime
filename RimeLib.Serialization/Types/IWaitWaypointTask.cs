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
	/// WaitWaypointTask, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact.<br/>
	/// Default of WaypointTask.RequiresStop: true in Beyond, Contact.<br/>
	/// </remarks>
	public interface IWaitWaypointTask :
		IWaypointTask
	{
		/// <remarks>
		/// WaitTime: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 1.0 in Beyond, Contact.<br/>
		/// </remarks>
		float WaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
