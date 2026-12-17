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

/// <summary>SimpleMovementActionBaseData, in Venice, Warsaw.</summary>
public interface ISimpleMovementActionBaseData : IMovementActionData
{
	/// <summary>In Venice, Warsaw.</summary>
	ISimpleMovementActionTimeData RunTimeInfo { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISimpleMovementActionTimeData StartTimeInfo { get; set; }
}
