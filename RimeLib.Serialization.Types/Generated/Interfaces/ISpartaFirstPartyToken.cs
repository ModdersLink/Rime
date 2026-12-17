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

/// <summary>SpartaFirstPartyToken, in Warsaw.</summary>
public interface ISpartaFirstPartyToken : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string ClientId { get; set; }
	/// <summary>In Warsaw.</summary>
	string Issuer { get; set; }
	/// <summary>In Warsaw.</summary>
	string ServiceName { get; set; }
	/// <summary>In Warsaw.</summary>
	string Token { get; set; }
}
