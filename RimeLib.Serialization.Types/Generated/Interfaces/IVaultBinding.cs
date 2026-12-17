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

/// <summary>VaultBinding, in Havana, Warsaw.</summary>
public interface IVaultBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultActive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultCancel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultDepthDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultEndHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultStartDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultStartHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VaultType { get; set; }
}
