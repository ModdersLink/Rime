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

/// <summary>TabletCommanderServiceStarProgression, in Warsaw.</summary>
public interface ITabletCommanderServiceStarProgression : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderAwardCriteria Criteria { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderAwardData ServiceStarAwardData { get; set; }
}
