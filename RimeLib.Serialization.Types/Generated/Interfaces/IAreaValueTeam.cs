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

/// <summary>AreaValueTeam, in Havana, Venice, Warsaw.</summary>
public interface IAreaValueTeam : IEbxSerializable
{
	int AreaValue { get; set; }
	TeamId Team { get; set; }
}
