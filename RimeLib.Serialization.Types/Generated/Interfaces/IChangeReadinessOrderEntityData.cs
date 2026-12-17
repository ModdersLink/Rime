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

/// <summary>ChangeReadinessOrderEntityData, in Venice.</summary>
public interface IChangeReadinessOrderEntityData : IBFOrderEntityData
{
	/// <summary>In Venice.</summary>
	bool AllowDecrease { get; set; }
	/// <summary>In Venice.</summary>
	ReadinessLevel Minimum { get; set; }
	/// <summary>In Venice.</summary>
	ReadinessLevel Pulse { get; set; }
}
