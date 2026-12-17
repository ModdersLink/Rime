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

/// <summary>FaceAnimationWaveMappings, in Havana, Venice, Warsaw.</summary>
public interface IFaceAnimationWaveMappings : IDataContainer
{
	IAntRef AntAsset { get; set; }
	List<IFaceAnimationWaveMapping> Mappings { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef OnInterruptedTalking { get; set; }
	IAntRef OnStartedTalking { get; set; }
}
