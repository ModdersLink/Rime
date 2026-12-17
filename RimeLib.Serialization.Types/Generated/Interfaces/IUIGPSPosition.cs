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

/// <summary>UIGPSPosition, in Havana, Venice, Warsaw.</summary>
public interface IUIGPSPosition : IEbxSerializable
{
	double Latitude { get; set; }
	double Longitude { get; set; }
	double SeaLevelOffset { get; set; }
}
