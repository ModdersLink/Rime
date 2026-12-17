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

/// <summary>MissileLockableInfoData, in Havana, Venice, Warsaw.</summary>
public interface IMissileLockableInfoData : IEbxSerializable
{
	float HeatSignature { get; set; }
	float RadarSignature { get; set; }
}
