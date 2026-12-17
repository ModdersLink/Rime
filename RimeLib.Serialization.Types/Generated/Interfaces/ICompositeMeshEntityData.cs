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

/// <summary>CompositeMeshEntityData, in Venice.</summary>
public interface ICompositeMeshEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	CtrRef<ICompositeMeshAsset> Mesh { get; set; }
}
