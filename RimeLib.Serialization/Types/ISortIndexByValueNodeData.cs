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
	/// SortIndexByValueNodeData, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto.<br/>
	/// </remarks>
	public interface ISortIndexByValueNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Regions: 'SortIndexByValueEntry[]' in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Havana, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IList<ISortIndexByValueEntry?> Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
