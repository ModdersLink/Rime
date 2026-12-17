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

/// <summary>SoldierParachuteBinding, in Havana, Venice, Warsaw.</summary>
public interface ISoldierParachuteBinding : IEbxSerializable
{
	IAntRef AccelerateBrake { get; set; }
	IAntRef Enabled { get; set; }
	IAntRef Pitch { get; set; }
	IAntRef Roll { get; set; }
	IAntRef SteerLeftRight { get; set; }
}
