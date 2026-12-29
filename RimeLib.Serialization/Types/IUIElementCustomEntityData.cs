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
	/// UIElementCustomEntityData, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
	/// </remarks>
	public interface IUIElementCustomEntityData :
		IUIElementEntityData
	{
		/// <remarks>
		/// Style: 'UIElementGenericStyle' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		IUIElementGenericStyle? Style
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'UIElementText' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: { Sid: "", Entries: null, VerticalAlignment: 2, HorizonalAlignment: 2, Multiline: false, Wordwrap: false } in DAI, Havana, Jupiter, PVZGW1, Warsaw, { Sid: "", Entries: null, VerticalAlignment: 2, HorizonalAlignment: 2, Wordwrap: false } in PVZGW2, { Sid: "", Entries: null, HorizonalAlignment: 2, VerticalAlignment: 2, Wordwrap: false } in Talladega.<br/>
		/// </remarks>
		IUIElementText Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyle: 'UIElementFontStyle' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'UIElementFontEffect' in PVZGW2, Talladega.<br/>
		/// Flags: none in PVZGW2, Talladega.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
