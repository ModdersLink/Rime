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
	/// BFUICallInsManagerConfigAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBFUICallInsManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RewardCategoryData: 'BFUICallInsCategoryData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUICallInsCategoryData?> RewardCategoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CallInsBinding: 'DiceDataBindingDefinitionAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? CallInsBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryData: 'BFUICallInsCategoryData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBFUICallInsCategoryData?> CategoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
