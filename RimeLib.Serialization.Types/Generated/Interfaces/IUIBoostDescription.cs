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

/// <summary>UIBoostDescription, in Warsaw.</summary>
public interface IUIBoostDescription : IUIItemDescription
{
	/// <summary>In Warsaw.</summary>
	string Category { get; set; }
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	string ImageName { get; set; }
	/// <summary>In Warsaw.</summary>
	string Label { get; set; }
	/// <summary>In Warsaw.</summary>
	RarenessLevel RarenessLevel { get; set; }
}
