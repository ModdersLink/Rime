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

/// <summary>Minimap2DTile, in Havana, Warsaw.</summary>
public interface IMinimap2DTile : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int ChildIndex0 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ChildIndex1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ChildIndex2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ChildIndex3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
}
