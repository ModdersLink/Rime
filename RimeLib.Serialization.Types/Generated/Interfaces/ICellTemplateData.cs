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

/// <summary>CellTemplateData, in Havana, Warsaw.</summary>
public interface ICellTemplateData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	UIServerFilterType FilterMapping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MappingID { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> WidgetTemplate { get; set; }
}
