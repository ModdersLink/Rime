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

/// <summary>SpartaUserTitleInfo, in Warsaw.</summary>
public interface ISpartaUserTitleInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ushort AdvancedDogTag { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort BasicDogTag { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	ulong PersonaId { get; set; }
	/// <summary>In Warsaw.</summary>
	int Rank { get; set; }
}
