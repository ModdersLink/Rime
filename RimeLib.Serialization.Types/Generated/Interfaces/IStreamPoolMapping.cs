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

/// <summary>StreamPoolMapping, in Havana, Warsaw.</summary>
public interface IStreamPoolMapping : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IStreamPoolAsset> StreamPool { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IStreamPoolSetup> StreamPoolSetup { get; set; }
}
