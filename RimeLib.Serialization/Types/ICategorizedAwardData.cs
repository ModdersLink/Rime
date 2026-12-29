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
	/// CategorizedAwardData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface ICategorizedAwardData
	{
		/// <remarks>
		/// Awards: 'AwardData[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IAwardData?> Awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'StatsCategoryBaseData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IStatsCategoryBaseData? Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'CategorizedAwardData[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<ICategorizedAwardData> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationOrder: 'AwardActivationOrder' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		AwardActivationOrder ActivationOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
