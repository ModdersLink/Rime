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

/// <summary>SpartaUserId, in Warsaw.</summary>
public interface ISpartaUserId : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string NucleusId { get; set; }
	/// <summary>In Warsaw.</summary>
	string PersonaId { get; set; }
	/// <summary>In Warsaw.</summary>
	string PersonaName { get; set; }
	/// <summary>In Warsaw.</summary>
	string SceNpId { get; set; }
	/// <summary>In Warsaw.</summary>
	string Xuid { get; set; }
}
