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

/// <summary>LogLinesMessageEntityInfo, in Warsaw.</summary>
public interface ILogLinesMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Warsaw.</summary>
	List<IMessageLineData> AdditionalMessages { get; set; }
	/// <summary>In Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Warsaw.</summary>
	string MessageSid { get; set; }
}
