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
	/// BFUICommoroseCosmeticsConfig, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUICommoroseCosmeticsConfig
	{
		/// <remarks>
		/// SlotDefaultItem: 'BFUICosmeticNoneItem' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SvgImage: null, NameSid: null, Image: null } in Glacier.<br/>
		/// </remarks>
		IBFUICosmeticNoneItem SlotDefaultItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'BFUICommoroseItemsCategory[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUICommoroseItemsCategory> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
