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

/// <summary>AntAnimationHandlerData, in Havana, Venice, Warsaw.</summary>
public interface IAntAnimationHandlerData : IEbxSerializable
{
	IAntAnimatableData Animatable { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IAntPackageAsset> AntPackageData { get; set; }
	/// <summary>In Venice.</summary>
	List<IGameplayBone> BonesToMirror { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AntControllerComplexity ControllerComplexity { get; set; }
	bool EnableMasterSlaveCopy { get; set; }
	bool IsProp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> JointEnabledFieldHashes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> JointOutputFieldHashes { get; set; }
	ILodBinding LodBinding { get; set; }
	bool ReportBackFromAnt { get; set; }
	IAntRef RootController { get; set; }
}
