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
	/// OpenWorldPlayEventSchedulesAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IOpenWorldPlayEventSchedulesAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Schedules: 'OpenWorldPlayEventSchedule[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IOpenWorldPlayEventSchedule> Schedules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockdownSchedules: 'OpenWorldPlayEventSchedule[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IOpenWorldPlayEventSchedule> LockdownSchedules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
