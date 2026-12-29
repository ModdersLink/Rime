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
	/// FrontendPlateArticle, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IFrontendPlateArticle :
		IDynamicContentArticle
	{
		/// <summary>
		/// The type of FrontendPlateArticle.Caption, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union CaptionUnion(ILocalizedString?, string);

		/// <summary>
		/// The type of FrontendPlateArticle.BodyText, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union BodyTextUnion(ILocalizedString?, string);

		/// <summary>
		/// The type of FrontendPlateArticle.ActionText, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union ActionTextUnion(ILocalizedString?, string);

		/// <remarks>
		/// Caption: 'LocalizedString' in Incom, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		CaptionUnion Caption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubCaption: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? SubCaption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyText: 'LocalizedString' in Incom, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		BodyTextUnion BodyText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionText: 'LocalizedString' in Incom, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		ActionTextUnion ActionText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'DynamicContentImage' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IDynamicContentImage? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreCode: 'CString' in Incom, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: "" in Incom, Whiteshark.<br/>
		/// </remarks>
		string StoreCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Url: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'CString' in Incom, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: "" in Incom, Whiteshark.<br/>
		/// </remarks>
		string Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VideoUri: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string VideoUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomPlateId: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string CustomPlateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeepLink: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string DeepLink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameAsset: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string GameAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Uri: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string Uri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingTag: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		new string TrackingTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageHandle: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int ImageHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
