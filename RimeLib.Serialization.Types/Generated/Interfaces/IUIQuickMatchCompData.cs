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

/// <summary>UIQuickMatchCompData, in Havana, Warsaw.</summary>
public interface IUIQuickMatchCompData : IUIComponentData
{
	/// <summary>In Warsaw.</summary>
	string BuyDlcNoTutorialButtons { get; set; }
	/// <summary>In Warsaw.</summary>
	string BuyDlcWithTutorialButtons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IQuickMatchFilterInfo> Filters { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NewbiePopupDescription { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NewbiePopupTitle { get; set; }
	/// <summary>In Warsaw.</summary>
	string NormalNoTutorialButtons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NormalPopupDescription { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NormalPopupTitle { get; set; }
	/// <summary>In Warsaw.</summary>
	string NormalWithTutorialButtons { get; set; }
}
