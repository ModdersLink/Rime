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

/// <summary>RigidMeshSocketTransform, in Venice, Warsaw.</summary>
public interface IRigidMeshSocketTransform : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IWeaponRegularSocketObjectData> SocketObject { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform Transform { get; set; }
}
