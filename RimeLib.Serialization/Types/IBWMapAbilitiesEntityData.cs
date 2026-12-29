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
	/// BWMapAbilitiesEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWMapAbilitiesEntityData :
		IActionIteratorEntityBaseData
	{
		/// <remarks>
		/// Mappings: 'BWMapAbilitiesEntityMapping[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWMapAbilitiesEntityMapping> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapFreeSlotsPriority: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? MapFreeSlotsPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveDuplicateMappings: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool RemoveDuplicateMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapFreeSlots: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool MapFreeSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
