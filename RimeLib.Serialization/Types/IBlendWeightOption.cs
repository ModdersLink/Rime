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
	/// BlendWeightOption, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBlendWeightOption :
		IBWHeadCustomizationOption
	{
		/// <remarks>
		/// BlendingAssets: 'BWHeadBlendingAsset[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWHeadBlendingAsset?> BlendingAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Geometries: 'BlendedHeadInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBlendedHeadInfo> Geometries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
