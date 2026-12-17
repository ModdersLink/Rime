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

/// <summary>LookConstraintsData, in Havana, Venice, Warsaw.</summary>
public interface ILookConstraintsData : IEbxSerializable
{
	float MaxLookPitch { get; set; }
	float MaxLookYaw { get; set; }
	float MinLookPitch { get; set; }
	float MinLookYaw { get; set; }
}
