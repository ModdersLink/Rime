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

/// <summary>UavCameraPointData, in Havana, Venice, Warsaw.</summary>
public interface IUavCameraPointData : IEbxSerializable
{
	float AccelerationTime { get; set; }
	float MaxTime { get; set; }
	float MinTime { get; set; }
	float Speed { get; set; }
}
