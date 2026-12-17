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

/// <summary>BotPriorityConfigData, in Venice.</summary>
public interface IBotPriorityConfigData : IDataContainer
{
	/// <summary>In Venice.</summary>
	float AngleOffset { get; set; }
	/// <summary>In Venice.</summary>
	bool AppliesToDecisions { get; set; }
	/// <summary>In Venice.</summary>
	bool AppliesToExecution { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 DebugColor { get; set; }
	/// <summary>In Venice.</summary>
	float Distance { get; set; }
	/// <summary>In Venice.</summary>
	int Period { get; set; }
}
