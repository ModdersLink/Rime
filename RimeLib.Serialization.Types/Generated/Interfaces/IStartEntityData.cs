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

/// <summary>StartEntityData, in Venice, Warsaw.</summary>
public interface IStartEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	bool IsDefault { get; set; }
	/// <summary>In Venice.</summary>
	float SortIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string StartName { get; set; }
}
