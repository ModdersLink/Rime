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

/// <summary>CriteriaStarCategoryInstance, in Venice, Warsaw.</summary>
public interface ICriteriaStarCategoryInstance : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IStatsCategoryBaseData> ParamX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IStatsCategoryBaseData> ParamY { get; set; }
}
