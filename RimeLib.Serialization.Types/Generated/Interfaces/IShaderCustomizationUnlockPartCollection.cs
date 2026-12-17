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

/// <summary>ShaderCustomizationUnlockPartCollection, in Venice, Warsaw.</summary>
public interface IShaderCustomizationUnlockPartCollection : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IObjectBlueprint> MeshBlueprints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ICustomizedMeshMaterialsData> MeshMaterials { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ShaderNodeName { get; set; }
}
