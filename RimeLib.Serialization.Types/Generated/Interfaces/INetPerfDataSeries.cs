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

/// <summary>NetPerfDataSeries, in Havana.</summary>
public interface INetPerfDataSeries : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IUIElementColor DataSeriesBackgroundFillColor { get; set; }
	/// <summary>In Havana.</summary>
	float DataSeriesHeight { get; set; }
	/// <summary>In Havana.</summary>
	NetPerfDataSeriesInfoType DataSeriesInfoType { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor DataSeriesLabelFontColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DataSeriesLabelFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	float DataSeriesLineWidth { get; set; }
	/// <summary>In Havana.</summary>
	string DataSeriesName { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor DataSeriesValuesFontColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DataSeriesValuesFontStyle { get; set; }
}
