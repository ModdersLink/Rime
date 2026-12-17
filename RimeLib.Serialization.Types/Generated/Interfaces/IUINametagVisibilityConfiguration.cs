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

/// <summary>UINametagVisibilityConfiguration, in Havana, Warsaw.</summary>
public interface IUINametagVisibilityConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityValues LookAtVisibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagVisibilityValues Visibility { get; set; }
}
