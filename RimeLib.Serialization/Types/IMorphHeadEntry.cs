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
	/// MorphHeadEntry, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMorphHeadEntry :
		IAsset
	{
		/// <remarks>
		/// GenericHeadAssetName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "1_MorphHead" in Madden25.<br/>
		/// </remarks>
		string GenericHeadAssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssociatedSkinTone: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25.<br/>
		/// </remarks>
		int AssociatedSkinTone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericHeadValue: 'GenericHead_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 400 in Madden25.<br/>
		/// </remarks>
		GenericHead_DBE GenericHeadValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
