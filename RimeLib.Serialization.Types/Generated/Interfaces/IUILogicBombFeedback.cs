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

/// <summary>UILogicBombFeedback, in Havana.</summary>
public interface IUILogicBombFeedback : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LifetimeStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TextureColor { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
}
