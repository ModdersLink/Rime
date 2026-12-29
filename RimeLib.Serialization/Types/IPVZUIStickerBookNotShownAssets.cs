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
	/// PVZUIStickerBookNotShownAssets, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUIStickerBookNotShownAssets
	{
		/// <remarks>
		/// UnlockAssetIdentifiers: 'UInt32[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<uint> UnlockAssetIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostAssetIdentifiers: 'UInt32[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<uint> BoostAssetIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableAssetIdentifiers: 'UInt32[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<uint> ConsumableAssetIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
