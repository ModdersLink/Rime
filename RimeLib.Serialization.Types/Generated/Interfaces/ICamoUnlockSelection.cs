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

/// <summary>CamoUnlockSelection, in Warsaw.</summary>
public interface ICamoUnlockSelection : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUnlockAssetBase> Asset { get; set; }
	/// <summary>In Warsaw.</summary>
	int Category { get; set; }
}
