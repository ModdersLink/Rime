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

/// <summary>OrderEntityData, in Venice.</summary>
public interface IOrderEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	string DebugName { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	float IssueOrderDelay { get; set; }
	/// <summary>In Venice.</summary>
	float OnCompleteTimeOut { get; set; }
	/// <summary>In Venice.</summary>
	float OnFailedTimeOut { get; set; }
	/// <summary>In Venice.</summary>
	ReadinessLevel ReadinessOnStart { get; set; }
}
