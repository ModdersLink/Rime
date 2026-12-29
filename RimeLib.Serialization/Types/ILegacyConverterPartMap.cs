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
	/// LegacyConverterPartMap, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25.<br/>
	/// </remarks>
	public interface ILegacyConverterPartMap :
		IAsset
	{
		/// <remarks>
		/// PartType: 'CString' in Madden25.<br/>
		/// Flags: LayoutImmutable in Madden25.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		string PartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemMap: 'LegacyConverterValueItemMap[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<ILegacyConverterValueItemMap> ItemMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
