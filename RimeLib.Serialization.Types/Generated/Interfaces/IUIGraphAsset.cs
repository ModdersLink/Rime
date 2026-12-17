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

/// <summary>UIGraphAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIGraphAsset : IAsset
{
	CtrRef<IUIAudioEventAsset> AudioEventMappings { get; set; }
	string BundleAssetName { get; set; }
	RefArray<IUINodeConnection> Connections { get; set; }
	RefArray<IUIEventAsset> EventList { get; set; }
	CtrRef<IGlobalNode> GlobalNode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4aUIGraphAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4bUIGraphAsset { get; set; }
	bool IsPs3UIGraphAsset { get; set; }
	bool IsWin32UIGraphAsset { get; set; }
	bool IsXenonUIGraphAsset { get; set; }
	bool Modal { get; set; }
	RefArray<IUINodeData> Nodes { get; set; }
	bool ProtectScreens { get; set; }
}
