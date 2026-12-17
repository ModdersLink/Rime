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

/// <summary>SupplySphereComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISupplySphereComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	ISupplyData SupplyData { get; set; }
}
