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

/// <summary>Quat, in Warsaw.</summary>
public interface IQuat : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float w { get; set; }
	/// <summary>In Warsaw.</summary>
	float x { get; set; }
	/// <summary>In Warsaw.</summary>
	float y { get; set; }
	/// <summary>In Warsaw.</summary>
	float z { get; set; }
}
