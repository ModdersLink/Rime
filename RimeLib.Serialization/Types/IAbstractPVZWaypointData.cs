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
	/// AbstractPVZWaypointData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IAbstractPVZWaypointData :
		IWaypointData
	{
		/// <remarks>
		/// BaseTask: 'WaypointBaseTaskData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Radius: 1.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IWaypointBaseTaskData BaseTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
