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

/// <summary>ScannerScoringHandlerData, in Havana.</summary>
public interface IScannerScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	string DefaultSoldierStatsCategoryCode { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ScannerStatsCategoryTree { get; set; }
}
