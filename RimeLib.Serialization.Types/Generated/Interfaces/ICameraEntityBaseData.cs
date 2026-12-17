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

/// <summary>CameraEntityBaseData, in Havana, Venice, Warsaw.</summary>
public interface ICameraEntityBaseData : ISpatialEntityData
{
	bool Enabled { get; set; }
	string NameId { get; set; }
	int Priority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ViewIndex { get; set; }
}
