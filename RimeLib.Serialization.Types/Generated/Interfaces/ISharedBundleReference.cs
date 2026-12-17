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

/// <summary>SharedBundleReference, in Havana.</summary>
public interface ISharedBundleReference : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IBundleHeapInfo Heap { get; set; }
	/// <summary>In Havana.</summary>
	string Name { get; set; }
}
