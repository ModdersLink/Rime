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
	/// UIElementFont, declared in DAI, Havana, Jupiter, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IUIElementFont
	{
		/// <remarks>
		/// ScaleformFontName: 'CString' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		string ScaleformFontName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontSize: 'Float32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 16.0 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float FontSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontSizeLocalization: 'UIElementFontSizeLocalization[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIElementFontSizeLocalization> FontSizeLocalization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
