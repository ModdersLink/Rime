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
	/// InventorySlotLimits, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IInventorySlotLimits :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SlotLimits: 'SlotLimit[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<ISlotLimit> SlotLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
