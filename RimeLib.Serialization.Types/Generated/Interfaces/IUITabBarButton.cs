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

/// <summary>UITabBarButton, in Havana, Warsaw.</summary>
public interface IUITabBarButton : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ButtonSelectable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NewContentProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string OnSelectedOutputEvent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SelectableProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Sid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VisibleProperty { get; set; }
}
