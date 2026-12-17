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

/// <summary>ScriptableProgressMeterEntityData, in Havana.</summary>
public interface IScriptableProgressMeterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float FullMeterDuration { get; set; }
	/// <summary>In Havana.</summary>
	float FullMeterValue { get; set; }
	/// <summary>In Havana.</summary>
	float GateSlowTimeMargin { get; set; }
	/// <summary>In Havana.</summary>
	List<float> GateTimeValues { get; set; }
	/// <summary>In Havana.</summary>
	string Header { get; set; }
	/// <summary>In Havana.</summary>
	bool JumpAutoOpenGates { get; set; }
	/// <summary>In Havana.</summary>
	List<float> JumpTimeValues { get; set; }
	/// <summary>In Havana.</summary>
	int NumSlices { get; set; }
	/// <summary>In Havana.</summary>
	float OutroDuration { get; set; }
}
