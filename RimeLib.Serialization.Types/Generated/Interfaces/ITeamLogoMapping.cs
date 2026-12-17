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

/// <summary>TeamLogoMapping, in Havana, Warsaw.</summary>
public interface ITeamLogoMapping : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	int Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> LogoTexture { get; set; }
}
