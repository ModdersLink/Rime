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
	/// DecalMenuPageProviderEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IDecalMenuPageProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// NewDecalsPage: 'DecalMenuPageData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { PageTitle: "", PageTexture: null } in Excalibur.<br/>
		/// </remarks>
		IDecalMenuPageData NewDecalsPage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllDecalsPage: 'DecalMenuPageData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { PageTitle: "", PageTexture: null } in Excalibur.<br/>
		/// </remarks>
		IDecalMenuPageData AllDecalsPage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pages: 'DecalMenuPage[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IDecalMenuPage> Pages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwatchPacks: 'LiveryDecalSwatchPackReference[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILiveryDecalSwatchPackReference?> SwatchPacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonTags: 'DecalMenuPageTags' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { DecalTagHashes: null } in Excalibur.<br/>
		/// </remarks>
		IDecalMenuPageTags CommonTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredPages: 'FilteredDecalMenuPageData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IFilteredDecalMenuPageData> FilteredPages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPageInfo: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int DesiredPageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideEmptyPages: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool HideEmptyPages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
