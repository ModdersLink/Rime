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

/// <summary>LoadLevelInfo, in Warsaw.</summary>
public interface ILoadLevelInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<IBlueprintBundlePreloadInfo> BlueprintBundlePreloads { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LevelSequenceNumber { get; set; }
	/// <summary>In Warsaw.</summary>
	ILevelSetup Setup { get; set; }
}
