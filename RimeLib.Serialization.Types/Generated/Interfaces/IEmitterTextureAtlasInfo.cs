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

/// <summary>EmitterTextureAtlasInfo, in Venice.</summary>
public interface IEmitterTextureAtlasInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	Vec2 MaxUv { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 MinUv { get; set; }
	/// <summary>In Venice.</summary>
	string TextureName { get; set; }
}
