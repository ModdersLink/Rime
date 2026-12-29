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
	/// HasClearTrajectory, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHasClearTrajectory :
		IMEBTreeBoolProvider
	{
		/// <remarks>
		/// Sensor: 'TrajectorySensor' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITrajectorySensor? Sensor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
