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

/// <summary>AnimatedSkeletonDatabase, in Venice.</summary>
public interface IAnimatedSkeletonDatabase : IDataContainer
{
	/// <summary>In Venice.</summary>
	List<IAnimatedSkeletonDatabaseItem> Items { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IRagdollAsset> Ragdolls { get; set; }
}
