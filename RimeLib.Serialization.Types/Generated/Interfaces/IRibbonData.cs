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

/// <summary>RibbonData, in Venice, Warsaw.</summary>
public interface IRibbonData : IVisualVectorShapeData
{
	/// <summary>In Venice, Warsaw.</summary>
	List<IRibbonPointData> RibbonPoints { get; set; }
}
