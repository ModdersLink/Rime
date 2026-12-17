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

/// <summary>PreferredRange, in Havana, Warsaw.</summary>
public interface IPreferredRange : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float End { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Ideal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Start { get; set; }
}
