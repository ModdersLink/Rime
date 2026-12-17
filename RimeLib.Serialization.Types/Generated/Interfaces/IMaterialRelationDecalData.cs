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

/// <summary>MaterialRelationDecalData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationDecalData : IPhysicsMaterialRelationPropertyData
{
	CtrRef<IDecalTemplateData> Decal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IDecalTemplateData> ExitDecal { get; set; }
}
