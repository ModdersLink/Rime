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

/// <summary>SphereData, in Havana, Venice, Warsaw.</summary>
public interface ISphereData : IBaseShapeData
{
	Vec3 Position { get; set; }
	float Radius { get; set; }
}
