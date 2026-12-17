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

/// <summary>MaterialRelationTireTrailData, in Havana, Warsaw.</summary>
public interface IMaterialRelationTireTrailData : IPhysicsMaterialRelationPropertyData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IRibbonVolumeTemplateData> ContactTrail { get; set; }
}
