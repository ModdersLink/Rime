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

/// <summary>ProceduralAwareness2TargetQueryComponentBinding, in Havana.</summary>
public interface IProceduralAwareness2TargetQueryComponentBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef FoundTarget { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef TargetPosition { get; set; }
}
