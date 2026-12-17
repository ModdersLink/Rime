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

/// <summary>PoseDefinition, in Warsaw.</summary>
public interface IPoseDefinition : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	IAntRef Animation { get; set; }
	/// <summary>In Warsaw.</summary>
	float AnimationDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IPoseTransitionBase> Transitions { get; set; }
}
