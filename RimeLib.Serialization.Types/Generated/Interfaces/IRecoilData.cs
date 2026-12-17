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

/// <summary>RecoilData, in Havana, Venice, Warsaw.</summary>
public interface IRecoilData : IEbxSerializable
{
	float MaxRecoilAngleX { get; set; }
	float MaxRecoilAngleY { get; set; }
	float MaxRecoilAngleZ { get; set; }
	float MaxRecoilFov { get; set; }
	float MinRecoilAngleX { get; set; }
	float MinRecoilAngleY { get; set; }
	float MinRecoilAngleZ { get; set; }
	float MinRecoilFov { get; set; }
	bool RecoilFollowsDispersion { get; set; }
}
