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

/// <summary>UITextureMappingAsset, in Havana, Warsaw.</summary>
public interface IUITextureMappingAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	UITextureMappingCompartment Compartment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableAtlas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceAtlas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUITextureMappingOutputEntry> Output { get; set; }
}
