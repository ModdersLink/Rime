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

/// <summary>AttachTransformLayerData, in Havana, Warsaw.</summary>
public interface IAttachTransformLayerData : ITransformLayerData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGameObjectData> AttachEntity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform AttachOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ChildBoneName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ParentBoneName { get; set; }
}
