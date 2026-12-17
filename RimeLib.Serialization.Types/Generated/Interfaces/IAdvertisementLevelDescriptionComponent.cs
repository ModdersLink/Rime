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

/// <summary>AdvertisementLevelDescriptionComponent, in Venice, Warsaw.</summary>
public interface IAdvertisementLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Venice, Warsaw.</summary>
	string Identifier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IAdvertisementZoneMember> Members { get; set; }
}
