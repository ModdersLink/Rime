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

/// <summary>AntEventEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAntEventEntityData : IEntityData
{
	bool AutoActivate { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	List<IAntEventData> OnEnterEvents { get; set; }
	List<IAntEventData> OnLeaveEvents { get; set; }
	List<IAntEventData> OnUpdateEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RequireLink { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	bool SendAsPlayerEvent { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
