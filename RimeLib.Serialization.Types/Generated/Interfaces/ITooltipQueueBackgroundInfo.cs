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

/// <summary>TooltipQueueBackgroundInfo, in Havana.</summary>
public interface ITooltipQueueBackgroundInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string ElementName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FillStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OutlineStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor StripesColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StripesStyle { get; set; }
}
