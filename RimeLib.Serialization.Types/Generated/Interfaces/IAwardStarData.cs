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

/// <summary>AwardStarData, in Venice, Warsaw.</summary>
public interface IAwardStarData : IAwardData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAwardStarNameData> StarTemplate { get; set; }
}
