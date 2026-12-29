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
	/// UIServerListFilterBarCompData, declared in DAI, Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIServerListFilterBarCompData :
		IUIComponentData
	{
		/// <remarks>
		/// SlotRanges: 'SlotRange[]' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IList<ISlotRange> SlotRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
