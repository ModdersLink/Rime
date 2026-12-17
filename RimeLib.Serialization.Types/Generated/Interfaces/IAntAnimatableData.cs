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

/// <summary>AntAnimatableData, in Havana, Venice, Warsaw.</summary>
public interface IAntAnimatableData : IEbxSerializable
{
	IAntRef Actor { get; set; }
	IAntRef LeftHandEffectorDisableOverride { get; set; }
	CtrRef<IMasterSkeletonAsset> MasterSkeletonAsset { get; set; }
	CtrRef<IProceduralAwarenessAntRefs> ProceduralAwareness { get; set; }
	IAntRef RightHandEffectorDisableOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef SceneOpMatrix { get; set; }
}
