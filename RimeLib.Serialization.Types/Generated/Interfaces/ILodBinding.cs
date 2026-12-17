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

/// <summary>LodBinding, in Havana, Venice, Warsaw.</summary>
public interface ILodBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AnimatableInstanceId { get; set; }
	IAntRef DisableControllerUpdate { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef DisableInterpolation_Bool { get; set; }
	IAntRef DisablePoseUpdate { get; set; }
	IAntRef DistanceFromCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ResetController { get; set; }
}
