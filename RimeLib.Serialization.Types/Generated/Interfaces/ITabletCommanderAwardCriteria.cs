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

/// <summary>TabletCommanderAwardCriteria, in Warsaw.</summary>
public interface ITabletCommanderAwardCriteria : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float AbsoluteValue { get; set; }
	/// <summary>In Warsaw.</summary>
	float CompletionValue { get; set; }
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	float OriginalValue { get; set; }
}
