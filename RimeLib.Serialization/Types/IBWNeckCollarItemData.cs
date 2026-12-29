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
	/// BWNeckCollarItemData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWNeckCollarItemData :
		ISimpleAppearanceItemData
	{
		/// <remarks>
		/// TargetBlendingAsset: 'BWNeckCollarBlendingAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWNeckCollarBlendingAsset? TargetBlendingAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphData: 'DynamicMorphNeckCollarData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDynamicMorphNeckCollarData? MorphData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
