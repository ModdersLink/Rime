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

/// <summary>SupportedShootingBinding, in Havana, Venice, Warsaw.</summary>
public interface ISupportedShootingBinding : IEbxSerializable
{
	IAntRef AnimatedCamera { get; set; }
	IAntRef DistToObject { get; set; }
	IAntRef ForwardVector { get; set; }
	IAntRef HeightOfObject { get; set; }
	IAntRef Pitch { get; set; }
	IAntRef Supported { get; set; }
	IAntRef SupportedPos { get; set; }
	IAntRef Undeploying { get; set; }
	IAntRef Yaw { get; set; }
}
