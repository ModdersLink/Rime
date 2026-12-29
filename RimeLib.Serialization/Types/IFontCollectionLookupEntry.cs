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
	/// FontCollectionLookupEntry, declared in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
	/// </remarks>
	public interface IFontCollectionLookupEntry
	{
		/// <remarks>
		/// CollectionBasePath: 'CString' in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string CollectionBasePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Language: 'LanguageFormat' in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw, none in MOHW.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		LanguageFormat Language
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCompleteCharset: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool HasCompleteCharset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
