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
	/// BWOptionsListEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBWOptionsListEntityData :
		IEntityData
	{
		/// <remarks>
		/// OptionsMenuAsset: 'BWOptionsMenu' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWOptionsMenu? OptionsMenuAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionsCategory: 'BWOptionsItem' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWOptionsItem? OptionsCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedItemIndex: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int SelectedItemIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
