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
	/// NFSCustomizationItemData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSCustomizationItemData :
		INFSItemData
	{
		/// <remarks>
		/// Tags: 'NFSItemTags' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		INFSItemTags Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'NFSLayoutSlotAsset[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<INFSLayoutSlotAsset?> Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
