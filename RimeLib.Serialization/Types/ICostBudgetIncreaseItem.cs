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
	/// CostBudgetIncreaseItem, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICostBudgetIncreaseItem
	{
		/// <remarks>
		/// Unlock: 'UnlockAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUnlockAsset? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostBudgetIncrease: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint CostBudgetIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
