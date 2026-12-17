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

/// <summary>EntryAimAssistTargetOptionsComponentData, in Warsaw.</summary>
public interface IEntryAimAssistTargetOptionsComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool AllowSoldierAsTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	float NotSnapZoomTargetAngle { get; set; }
}
