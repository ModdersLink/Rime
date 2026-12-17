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

/// <summary>SpartaEorAwardInfo, in Warsaw.</summary>
public interface ISpartaEorAwardInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string Code { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Count { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Record { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
}
