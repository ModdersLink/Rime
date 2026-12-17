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

/// <summary>BFModMaskMapping, in Warsaw.</summary>
public interface IBFModMaskMapping : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string License { get; set; }
	/// <summary>In Warsaw.</summary>
	BFModMask MaskBit { get; set; }
	/// <summary>In Warsaw.</summary>
	string ModName { get; set; }
}
