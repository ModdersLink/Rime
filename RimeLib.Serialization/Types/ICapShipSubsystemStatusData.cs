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
	/// CapShipSubsystemStatusData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICapShipSubsystemStatusData :
		IDataContainer
	{
		/// <remarks>
		/// Subsystems: 'SubsystemStatus[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ISubsystemStatus?> Subsystems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
