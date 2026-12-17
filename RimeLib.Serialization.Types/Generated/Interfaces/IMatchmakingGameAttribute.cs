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

/// <summary>MatchmakingGameAttribute, in Venice.</summary>
public interface IMatchmakingGameAttribute : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string Attribute { get; set; }
	/// <summary>In Venice.</summary>
	bool Override { get; set; }
	/// <summary>In Venice.</summary>
	string Value { get; set; }
}
