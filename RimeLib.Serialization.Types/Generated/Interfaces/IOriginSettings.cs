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

/// <summary>OriginSettings, in Havana, Warsaw.</summary>
public interface IOriginSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowProductionEnvironment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string AuthCodeClientId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ContentId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Language { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Log { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MultiplayerId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Title { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	OriginTokenType TokenType { get; set; }
}
