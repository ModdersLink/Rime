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
	/// TimedDiscountItemInstance, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface ITimedDiscountItemInstance :
		IAsset
	{
		/// <remarks>
		/// TimedDiscountItem: 'TimedDiscountItemData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		ITimedDiscountItemData? TimedDiscountItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiscountPercent: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		float DiscountPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTime: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string StartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTime: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string EndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplicableItemIds: 'ItemData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IItemData?> ApplicableItemIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplicableItemTagIds: 'ItemTagId[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IItemTagId?> ApplicableItemTagIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
