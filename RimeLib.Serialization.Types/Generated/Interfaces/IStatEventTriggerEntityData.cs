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

/// <summary>StatEventTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IStatEventTriggerEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	string MiscParamX { get; set; }
	string MiscParamY { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ParamX { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ParamY { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	StatEventCast SendTo { get; set; }
	/// <summary>In Venice.</summary>
	bool SendToAll { get; set; }
	StatEvent StatEvent { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
