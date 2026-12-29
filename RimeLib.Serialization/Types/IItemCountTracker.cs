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
	/// ItemCountTracker, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IItemCountTracker
	{
		/// <remarks>
		/// Item: 'ItemData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IItemData? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemCountFlag: 'PlotFlagReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact.<br/>
		/// </remarks>
		IPlotFlagReference ItemCountFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
