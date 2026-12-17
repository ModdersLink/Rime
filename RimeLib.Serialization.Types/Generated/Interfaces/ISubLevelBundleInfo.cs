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

/// <summary>SubLevelBundleInfo, in Warsaw.</summary>
public interface ISubLevelBundleInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int CompartmentIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	IBundleHeapInfo HeapInfo { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsBlueprintBundle { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort ParentSubLevelId { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Priority { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SubLevelId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort SubLevelNameInx { get; set; }
}
