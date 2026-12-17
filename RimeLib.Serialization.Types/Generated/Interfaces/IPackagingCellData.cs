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

/// <summary>PackagingCellData, in Venice.</summary>
public interface IPackagingCellData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IPackagingRule> Rules { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec2> Shape { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IPackagingCellData> Targets { get; set; }
}
