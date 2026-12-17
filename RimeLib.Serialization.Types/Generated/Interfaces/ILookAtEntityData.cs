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

/// <summary>LookAtEntityData, in Venice, Warsaw.</summary>
public interface ILookAtEntityData : ISpatialEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseStaticDirection { get; set; }
}
