///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>MoveSettings, in Havana, Warsaw.</summary>
public interface IMoveSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Fire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireTargetDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsEvasive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	MoveSpeed MoveSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAntEnumeration> MoveStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISprintSettings> Sprint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartEvasiveThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IStartStopSettings> StartStop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StopEvasiveThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWalkSettings> Walk { get; set; }
}
