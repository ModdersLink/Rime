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

/// <summary>PoseConstraintsData, in Havana, Venice, Warsaw.</summary>
public interface IPoseConstraintsData : IEbxSerializable
{
	bool CrouchPose { get; set; }
	bool PronePose { get; set; }
	bool StandPose { get; set; }
}
