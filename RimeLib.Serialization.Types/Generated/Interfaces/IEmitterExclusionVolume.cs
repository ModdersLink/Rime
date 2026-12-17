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

/// <summary>EmitterExclusionVolume, in Havana, Warsaw.</summary>
public interface IEmitterExclusionVolume : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Forward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 HalfExtents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Left { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 Up { get; set; }
}
