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

/// <summary>SimpleAnimationControlComponentData, in Venice, Warsaw.</summary>
public interface ISimpleAnimationControlComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	int AnimationEntitySpacePriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISimpleAnimationControlBinding Binding { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Run { get; set; }
}
