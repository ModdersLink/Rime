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

/// <summary>RegistryContainer, in Venice.</summary>
public interface IRegistryContainer : IDataContainer
{
	/// <summary>In Venice.</summary>
	RefArray<IDataContainer> AssetRegistry { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IDataContainer> BlueprintRegistry { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IDataContainer> EntityRegistry { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IDataContainer> ReferenceObjectRegistry { get; set; }
}
