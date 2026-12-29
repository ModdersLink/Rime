///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SerialConditionNodeData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ISerialConditionNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Sections: 'SerialConditionEntry[]' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<ISerialConditionEntry?> Sections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
