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

/// <summary>BlueprintBundleReference, in Havana, Warsaw.</summary>
public interface IBlueprintBundleReference : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint BaseBundleHash { get; set; }
	/// <summary>In Havana.</summary>
	bool ContainsControllable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	List<ISharedBundleReference> Parents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBlueprintBundleSettings Settings { get; set; }
}
