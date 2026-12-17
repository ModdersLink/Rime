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

/// <summary>StatSpamSetting, in Havana, Venice, Warsaw.</summary>
public interface IStatSpamSetting : IEbxSerializable
{
	uint AmountLimit { get; set; }
	StatEvent Event { get; set; }
	bool PlayerToPlayer { get; set; }
	float TimeLimit { get; set; }
}
