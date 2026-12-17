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

/// <summary>CriteriaAward, in Havana, Venice, Warsaw.</summary>
public interface ICriteriaAward : IEbxSerializable
{
	CtrRef<IAwardData> Award { get; set; }
	uint Count { get; set; }
	string Sid { get; set; }
}
