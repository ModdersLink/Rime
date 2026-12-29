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
	/// CommunityCampaign, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ICommunityCampaign :
		IAsset
	{
		/// <remarks>
		/// Name: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		new string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hyperlinks: 'CString[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<string> Hyperlinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Comment: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string Comment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CampaignType: 'CommunityCampaignType' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		CommunityCampaignType CampaignType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeginDate: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string BeginDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndDate: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string EndDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsImage: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string NewsImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsCampaignId: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string NewsCampaignId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsDateDescriptionParam: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string NewsDateDescriptionParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsTemplate: 'CommunityNewsTemplate' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		CommunityNewsTemplate NewsTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CampaignValue: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string CampaignValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CampaignValueType: 'CommunityCampaignValueType' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, Roboto.<br/>
		/// </remarks>
		CommunityCampaignValueType CampaignValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonusCategories: 'TimeLimitedFeatureType[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<TimeLimitedFeatureType> BonusCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiscountItemSystem: 'ItemSystemData' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IItemSystemData? DiscountItemSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiscountItemIds: 'ItemData[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IItemData?> DiscountItemIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiscountItemTagIds: 'ItemTagId[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IItemTagId?> DiscountItemTagIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
