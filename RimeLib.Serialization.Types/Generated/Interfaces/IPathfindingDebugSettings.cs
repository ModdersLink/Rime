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

/// <summary>PathfindingDebugSettings, in Venice, Warsaw.</summary>
public interface IPathfindingDebugSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DepthTest { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawClientMotion { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawConnections { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawCurPathSection { get; set; }
	/// <summary>In Warsaw.</summary>
	float DrawDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawFilledPolygons { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMemory { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMoverAttractions { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMoverCylinders { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMoverGoals { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMoverGoalsReached { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMoverState { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawObstacles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawPolygonOutline { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawRepulsors { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTimings { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OriginalPaths { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PotentialObstacles { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RandomPositions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	PathfindingReplayMode ReplayMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TextOffsetY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TextStartX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TextStartY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TypesToDrawMask { get; set; }
}
