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
	/// SprayAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISprayAsset :
		ICommoRoseCollectibleBaseAsset
	{
		/// <remarks>
		/// ImageBundle: 'SharedBundleReference' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Name: "", Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } } in Glacier.<br/>
		/// </remarks>
		ISharedBundleReference ImageBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundledTextureName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string BundledTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
