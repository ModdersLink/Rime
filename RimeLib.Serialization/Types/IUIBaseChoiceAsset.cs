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
	/// UIBaseChoiceAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIBaseChoiceAsset :
		IAsset
	{
		/// <remarks>
		/// ChoicePageTitle: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference ChoicePageTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Breadcrumbs: 'LocalizedStringReference[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ILocalizedStringReference> Breadcrumbs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftChoice: 'UIBaseChoiceOption' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { OptionTexture: null, OptionTitle: { StringId: 0 }, OptionShortDesc: { StringId: 0 }, OptionDesc: { StringId: 0 }, OptionId: "" } in DAI.<br/>
		/// </remarks>
		IUIBaseChoiceOption LeftChoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightChoice: 'UIBaseChoiceOption' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { OptionTexture: null, OptionTitle: { StringId: 0 }, OptionShortDesc: { StringId: 0 }, OptionDesc: { StringId: 0 }, OptionId: "" } in DAI.<br/>
		/// </remarks>
		IUIBaseChoiceOption RightChoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
