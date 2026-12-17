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

/// <summary>UIOptionsOption, in Havana, Warsaw.</summary>
public interface IUIOptionsOption : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ApplyOnChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICustomOptionData> CustomData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string EventName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementInclusionSettings Inclusion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsButton { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string OffLabel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string OnLabel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IProfileOptionData> OptionData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PlayerShownName { get; set; }
	/// <summary>In Warsaw.</summary>
	string SelectedEventName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIOptionsSliderDisplay SliderDisplayMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIOptionsSpecialCase SpecialCase { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VisibilityPropertyName { get; set; }
}
