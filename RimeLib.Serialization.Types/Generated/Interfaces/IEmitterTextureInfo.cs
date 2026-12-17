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

/// <summary>EmitterTextureInfo, in Venice.</summary>
public interface IEmitterTextureInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float AnimationFrameColumnCount { get; set; }
	/// <summary>In Venice.</summary>
	float AnimationFrameCount { get; set; }
	/// <summary>In Venice.</summary>
	bool EnableAnimation { get; set; }
	/// <summary>In Venice.</summary>
	string NormalmapName { get; set; }
	/// <summary>In Venice.</summary>
	string TextureName { get; set; }
}
