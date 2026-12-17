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

/// <summary>BreakableRuinComponentData, in Venice.</summary>
public interface IBreakableRuinComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	CtrRef<IObjectBlueprint> RuinModel { get; set; }
}
