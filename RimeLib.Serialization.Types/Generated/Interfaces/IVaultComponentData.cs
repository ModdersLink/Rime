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

/// <summary>VaultComponentData, in Havana, Warsaw.</summary>
public interface IVaultComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	IVaultBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVault1pOnlyBinding Binding1pOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVault3pOnlyBinding Binding3pOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartHeightMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartHeightMin { get; set; }
	/// <summary>In Havana.</summary>
	IMaterialDecl VaultThroughMaterial { get; set; }
}
