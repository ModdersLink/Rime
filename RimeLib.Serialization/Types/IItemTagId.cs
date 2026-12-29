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
	/// ItemTagId, declared in Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IItemTagId :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Tag: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdHash: 'UInt32' in Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Excalibur, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint IdHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
