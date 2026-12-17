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

/// <summary>LuaRunnerScriptEntityData, in Havana, Warsaw.</summary>
public interface ILuaRunnerScriptEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AddToDebugDisplay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoStartExecutingPerFrame { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoStartForInitialization { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILuaRunnerCompiledLua> CompiledLua { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ExecuteOnPropertyChangeType ExecuteOnPropertyChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputBoolProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputFloatProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputIntProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputStringProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputTransformProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputVec3Properties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputBoolProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputFloatProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputIntProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputStringProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputTransformProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputVec3Properties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int PriorityForExecutingPerFrame { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RunOnPropertyChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Script { get; set; }
}
