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
	/// BFUIActionPromptAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIActionPromptAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Data: 'BFUIActionPromptData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Color: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, PromptStringData: null, _field_0x0ab6132f: null, HideAfterTime: 0.0, HideForTime: 0.0, Priority: 0, ActionPromptType: 0, _field_0x68b7af66: 0.0, _field_0x54760ff0: false, _field_0x1af92542: false } in Glacier.<br/>
		/// </remarks>
		IBFUIActionPromptData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint AssetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
