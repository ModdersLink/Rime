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
	/// MPServerMappingCraftingSlot, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPServerMappingCraftingSlot :
		IMPServerMappingBase
	{
		/// <remarks>
		/// GameCraftingSlotType: 'CraftingSlotType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		CraftingSlotType GameCraftingSlotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
