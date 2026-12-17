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

/// <summary>MultitrackData, in Havana.</summary>
public interface IMultitrackData : IDataContainer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LayerControlParameter { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Layers { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RangeFade { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RangeFadeControlParameter { get; set; }
}
