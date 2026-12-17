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

/// <summary>AwardStarNameInstance, in Venice, Warsaw.</summary>
public interface IAwardStarNameInstance : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IStatsCategoryBaseData> Category { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
}
