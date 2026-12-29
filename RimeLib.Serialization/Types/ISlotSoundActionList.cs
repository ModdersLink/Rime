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
	/// SlotSoundActionList, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ISlotSoundActionList :
		IAsset
	{
		/// <remarks>
		/// SlotList: 'SlotSoundAction[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISlotSoundAction?> SlotList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
