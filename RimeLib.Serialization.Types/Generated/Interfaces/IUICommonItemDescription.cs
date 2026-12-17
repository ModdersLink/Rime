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

/// <summary>UICommonItemDescription, in Havana.</summary>
public interface IUICommonItemDescription : IUIItemWithRarenessDescription
{
	/// <summary>In Havana.</summary>
	string Category { get; set; }
	/// <summary>In Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	/// <summary>In Havana.</summary>
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	/// <summary>In Havana.</summary>
	string TexturePath { get; set; }
	/// <summary>In Havana.</summary>
	string UnlockTexturePath { get; set; }
}
