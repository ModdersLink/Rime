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

/// <summary>BlueprintBundleSettings, in Havana, Warsaw.</summary>
public interface IBlueprintBundleSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IBundleSettingsInfo BundleSettingsInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBundleHeapInfo Heap { get; set; }
}
