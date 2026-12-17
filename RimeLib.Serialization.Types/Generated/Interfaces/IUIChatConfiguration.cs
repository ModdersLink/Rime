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

/// <summary>UIChatConfiguration, in Havana, Warsaw.</summary>
public interface IUIChatConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUICppScreenData> ChatScreenData { get; set; }
}
