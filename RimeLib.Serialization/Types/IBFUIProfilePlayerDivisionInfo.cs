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
	/// BFUIProfilePlayerDivisionInfo, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIProfilePlayerDivisionInfo
	{
		/// <remarks>
		/// DetailedDivisionInfo: 'BFUIDetailedDivisionInfo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CurrentDivisionInfo: { ColorListValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Texture: null, Name: null, MediumTexture: null, LargeTexture: null, TierTextureSmall: null, TierTexture: null, TierNumber: 0, rankedPoints: 0, _field_0x82176cd4: 0, divisionNumber: 0, _field_0x312591dc: false, IsValid: false }, NextDivisionInfo: { ColorListValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Texture: null, Name: null, MediumTexture: null, LargeTexture: null, TierTextureSmall: null, TierTexture: null, TierNumber: 0, rankedPoints: 0, _field_0x82176cd4: 0, divisionNumber: 0, _field_0x312591dc: false, IsValid: false }, RewardList: null, _field_0xa2ab6c42: 0, _field_0x82176cd4: 0, _field_0x01fc5312: 0, _field_0xc1b730b0: false } in Glacier.<br/>
		/// </remarks>
		IBFUIDetailedDivisionInfo DetailedDivisionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextReward: '_type_0xbfc61d61' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Division: { ColorListValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Texture: null, Name: null, MediumTexture: null, LargeTexture: null, TierTextureSmall: null, TierTexture: null, TierNumber: 0, rankedPoints: 0, _field_0x82176cd4: 0, divisionNumber: 0, _field_0x312591dc: false, IsValid: false }, RewardList: null, HasNextReward: false } in Glacier.<br/>
		/// </remarks>
		I_type_0xbfc61d61 NextReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeasonId: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string SeasonId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistId: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string PlaylistId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// divisionList: 'BFUIProfileDivisionListItem[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIProfileDivisionListItem> divisionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentDeltaRp: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int CurrentDeltaRp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentRp: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int CurrentRp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionType: 'BFUIDivisionProgressionType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIDivisionProgressionType ProgressionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
