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

/// <summary>AILocoVaultBinding, in Havana, Venice, Warsaw.</summary>
public interface IAILocoVaultBinding : IEbxSerializable
{
	IAntRef DistanceAfterVault { get; set; }
	IAntRef DistanceBeforeVault { get; set; }
	IAntRef HeightAfterVault { get; set; }
	IAntRef HeightBeforeVault { get; set; }
	IAntRef LengthOfVaultableObject { get; set; }
	IAntRef Vault { get; set; }
	IAntRef VaultType { get; set; }
}
