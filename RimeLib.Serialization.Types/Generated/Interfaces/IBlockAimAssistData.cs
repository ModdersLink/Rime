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

/// <summary>BlockAimAssistData, in Warsaw.</summary>
public interface IBlockAimAssistData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float BlockingRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	float LifeTime { get; set; }
}
