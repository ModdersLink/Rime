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

/// <summary>PrecomputeCache, in Venice.</summary>
public interface IPrecomputeCache : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool CachedDataEnable { get; set; }
	/// <summary>In Venice.</summary>
	GUID Guid { get; set; }
	/// <summary>In Venice.</summary>
	string Key { get; set; }
}
