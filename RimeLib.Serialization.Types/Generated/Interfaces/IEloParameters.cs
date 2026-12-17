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

/// <summary>EloParameters, in Venice.</summary>
public interface IEloParameters : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	List<IEloExpectedFunctionPoint> Expected { get; set; }
	/// <summary>In Venice.</summary>
	List<IEloFunctionPoint> KCompetitor { get; set; }
	/// <summary>In Venice.</summary>
	List<IEloFunctionPoint> KLoser { get; set; }
	/// <summary>In Venice.</summary>
	List<IEloFunctionPoint> KNewbie { get; set; }
	/// <summary>In Venice.</summary>
	List<IEloFunctionPoint> KWinner { get; set; }
}
