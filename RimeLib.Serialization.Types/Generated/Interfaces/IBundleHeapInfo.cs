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

/// <summary>BundleHeapInfo, in Havana, Warsaw.</summary>
public interface IBundleHeapInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowGrow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	BundleHeapType HeapType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint InitialSize { get; set; }
}
