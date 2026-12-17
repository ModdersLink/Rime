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

/// <summary>PickupSettingsData, in Havana, Venice, Warsaw.</summary>
public interface IPickupSettingsData : IEbxSerializable
{
	Vec3 MeshRenderOffset { get; set; }
	Vec3 MeshRenderRotation { get; set; }
}
