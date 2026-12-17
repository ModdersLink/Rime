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

/// <summary>DebrisHavokInfo, in Venice, Warsaw.</summary>
public interface IDebrisHavokInfo : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IHavokAsset> HavokAsset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ReserveCount { get; set; }
}
