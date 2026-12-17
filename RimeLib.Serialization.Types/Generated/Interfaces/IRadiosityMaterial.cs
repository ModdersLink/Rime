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

/// <summary>RadiosityMaterial, in Venice, Warsaw.</summary>
public interface IRadiosityMaterial : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Color { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Emissive { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
}
