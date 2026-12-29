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
	/// StoreItem, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IStoreItem
	{
		/// <remarks>
		/// Item: 'BaseItemAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseItemAsset? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockPlotCondition: 'PlotConditionReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { ConditionSchematic: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in DAI.<br/>
		/// </remarks>
		IPlotConditionReference UnlockPlotCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberInStock: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int NumberInStock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
