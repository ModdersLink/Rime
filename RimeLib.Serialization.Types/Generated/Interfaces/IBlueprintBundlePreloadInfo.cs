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

/// <summary>BlueprintBundlePreloadInfo, in Warsaw.</summary>
public interface IBlueprintBundlePreloadInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int Compartment { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	int ParentCompartment { get; set; }
}
