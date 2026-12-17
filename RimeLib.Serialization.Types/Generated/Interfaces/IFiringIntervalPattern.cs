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

/// <summary>FiringIntervalPattern, in Havana, Warsaw.</summary>
public interface IFiringIntervalPattern : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IInterval> Interval { get; set; }
}
