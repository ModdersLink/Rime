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

/// <summary>HavanaButtonBarAlphaAnimButtonEntityData, in Havana.</summary>
public interface IHavanaButtonBarAlphaAnimButtonEntityData : IBFUIElementButtonBarButtonEntityData
{
	/// <summary>In Havana.</summary>
	bool AnimationAutoStart { get; set; }
	/// <summary>In Havana.</summary>
	float AnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool AnimationLoop { get; set; }
}
