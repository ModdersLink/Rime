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
	/// UIStickerBookAccessoryCategory, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IUIStickerBookAccessoryCategory :
		IDataContainer
	{
		/// <remarks>
		/// Label: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Desc: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string Desc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accessories: 'UIStickerBookUnlock[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IUIStickerBookUnlock> Accessories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
