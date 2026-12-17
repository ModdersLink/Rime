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

/// <summary>RegulatedSteering, in Havana, Warsaw.</summary>
public interface IRegulatedSteering : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	IPID PID { get; set; }
}
