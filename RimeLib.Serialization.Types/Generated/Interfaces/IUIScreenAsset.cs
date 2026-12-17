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

/// <summary>UIScreenAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIScreenAsset : IUIGraphAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	UIScreenPurpose Purpose { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SwfPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIAsset> UIAsset { get; set; }
}
