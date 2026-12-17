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

/// <summary>UIHavanaEvidenceDetailWidgetData, in Havana.</summary>
public interface IUIHavanaEvidenceDetailWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleLeft { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleRight { get; set; }
	/// <summary>In Havana.</summary>
	float scrollBarMargin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> scrollBarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float scrollBarWidth { get; set; }
}
