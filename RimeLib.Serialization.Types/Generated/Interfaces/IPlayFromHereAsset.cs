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

/// <summary>PlayFromHereAsset, in Venice.</summary>
public interface IPlayFromHereAsset : IAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<IAnimatedSkeletonDatabase> AnimatedSkeletonDatabase { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAntProjectAsset> AntProject { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IBlueprint> Soldier { get; set; }
}
