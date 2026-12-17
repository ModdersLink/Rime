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

/// <summary>BurstIntervalPattern, in Havana, Warsaw.</summary>
public interface IBurstIntervalPattern : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IBurstInterval> BurstInterval { get; set; }
}
