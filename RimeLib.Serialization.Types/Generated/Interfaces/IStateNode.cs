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

/// <summary>StateNode, in Havana, Venice, Warsaw.</summary>
public interface IStateNode : IUINodeData
{
	CtrRef<IUINodePort> Hide { get; set; }
	CtrRef<IUINodePort> In { get; set; }
	RefArray<IUINodePort> Inputs { get; set; }
	RefArray<IUINodePort> Outputs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RenderToRootView { get; set; }
	bool RenderToTexture { get; set; }
	CtrRef<IUIScreenAsset> Screen { get; set; }
	CtrRef<IUINodePort> Show { get; set; }
}
